//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//

namespace Jeninnet.Localization.Tests;

/// <summary>
/// NEW-01 — genuine EF Core runtime verification for the SQL Server-backed localization store.
/// Requires a connection string through <c>JENINNET_TEST_SQLSERVER_CONNECTION</c>; when the
/// variable is unset or the engine is unreachable the test is inconclusive. The test exercises the
/// real registration path (<c>AddEntityFrameworkLocalizationStore</c>), the real context factory,
/// real EF queries against the provided test database, an independent raw-SQL mutation path proving
/// the reads are live/stateless, and the documented no-op <c>ReloadAsync</c> semantics.
/// </summary>
[TestClass]
[DoNotParallelize]
public class EntityFrameworkCoreRuntimeTests {
    private const string SQLSERVER_CONNECTION_ENV = "JENINNET_TEST_SQLSERVER_CONNECTION";

    private static readonly string[] _ownerCandidates = ["Alpha", "Beta"];

    /// <summary>
    /// Verifies that ef core store runtime lookup against real sql server.
    /// </summary>
    [TestMethod]
    public async Task EfCoreStore_RuntimeLookup_AgainstRealSqlServerAsync() {
        var connectionString = RequireEnvironment();

        // The store schema is created idempotently inside the provided test database via
        // EnsureCreatedAsync, so the R29 runtime path runs under the same minimal permissions
        // as the production user (no admin or dedicated-database requirements). Because
        // EnsureCreated treats ANY existing table as "schema already present", placeholder
        // tables from the sibling provider runtime test are dropped first so the EF schema
        // creation is deterministic regardless of test ordering; the login is db_owner of the
        // provided test database.
        await using(var setup = new SqlConnection(connectionString)) {
            await setup.OpenAsync(TestContext.CancellationToken);
            await ExecuteAsync(setup, """
                IF OBJECT_ID(N'dbo.LocalizedStrings', N'U') IS NOT NULL DROP TABLE dbo.LocalizedStrings;
                IF OBJECT_ID(N'dbo.LocalizationMessages', N'U') IS NOT NULL DROP TABLE dbo.LocalizationMessages;
                IF OBJECT_ID(N'dbo.AuditRecords', N'U') IS NOT NULL DROP TABLE dbo.AuditRecords;
                IF OBJECT_ID(N'dbo.StringVersions', N'U') IS NOT NULL DROP TABLE dbo.StringVersions;
                IF OBJECT_ID(N'dbo.CatalogState', N'U') IS NOT NULL DROP TABLE dbo.CatalogState;
                    IF OBJECT_ID(N'dbo.StringNotes', N'U') IS NOT NULL DROP TABLE dbo.StringNotes;
                """, TestContext.CancellationToken);
        }

        var services = new ServiceCollection();
        services.AddEntityFrameworkLocalizationStore(connectionString);
        await using var provider = services.BuildServiceProvider();

        var factory = provider.GetRequiredService<IDbContextFactory<LocalizationDataContext>>();
        await using(var context = await factory.CreateDbContextAsync(TestContext.CancellationToken)) {
            await context.Database.EnsureCreatedAsync(TestContext.CancellationToken);
            context.LocalizedStrings.RemoveRange(await context.LocalizedStrings.ToListAsync(TestContext.CancellationToken));
            context.LocalizedStrings.AddRange(
                new LocalizedStringEntry(Guid.NewGuid(), "SampleModel", "en-US", "Greeting", "Hello"),
                new LocalizedStringEntry(Guid.NewGuid(), "SampleModel", "nl-NL", "Greeting", "Hallo"),
                new LocalizedStringEntry(Guid.NewGuid(), "SampleModel", "en-US", "Required.Message", "Required!"));
            await context.SaveChangesAsync(TestContext.CancellationToken);
        }

        var store = provider.GetRequiredService<ILocalizationStore>();
        ReferenceEquals(store, provider.GetRequiredService<ILocalizationStore>()).Should().BeTrue(
            "the store is a container-owned singleton using the context factory lifetime");

        // Culture-sensitive exact lookup through the real store.
        (await store.GetStringAsync("SampleModel", "en-US", "Greeting", TestContext.CancellationToken)).Value.Should().Be("Hello");
        (await store.GetStringAsync("SampleModel", "nl-NL", "Greeting", TestContext.CancellationToken)).Value.Should().Be("Hallo");
        (await store.GetStringAsync("SampleModel", "en-US", "Missing", TestContext.CancellationToken)).IsMissing().Should().BeTrue(
            "a missing resource surfaces the canonical missing entry");

        // Resource-set path.
        var resourceSet = await store.GetResourceSetAsync("SampleModel", "en-US", TestContext.CancellationToken);
        resourceSet.Should().NotBeNull("the seeded resource set must resolve");
        var resolvedResourceSet = resourceSet ?? throw new InvalidOperationException("the seeded resource set must resolve");
        (await resolvedResourceSet.GetStringAsync("Greeting", TestContext.CancellationToken)).Value.Should().Be("Hello");
        (await store.GetResourceSetAsync("SampleModel", "de-DE", TestContext.CancellationToken)).Should().BeNull(
            "a resource set with no persisted entries does not exist");

        string[] expectedCultures = ["en-US", "nl-NL"];
        (await store.GetSupportedCulturesAsync(TestContext.CancellationToken)).Should().BeEquivalentTo(expectedCultures);

        // Independent mutation path: raw SQL updates the persisted row.
        await using(var raw = new SqlConnection(connectionString)) {
            await raw.OpenAsync(TestContext.CancellationToken);
            (await ExecuteAsync(raw, "UPDATE LocalizedStrings SET Value = N'Updated' WHERE ResourceSet = N'SampleModel' AND Culture = N'en-US' AND Name = N'Greeting'", TestContext.CancellationToken))
                .Should().Be(1);
        }

        // Live visibility without any reload or cache invalidation.
        (await store.GetStringAsync("SampleModel", "en-US", "Greeting", TestContext.CancellationToken)).Value.Should().Be("Updated",
            "EF-backed reads are live/stateless: externally persisted changes are visible immediately");

        // The documented no-op ReloadAsync remains consistent with live reads.
        await store.ReloadAsync(TestContext.CancellationToken);
        (await store.GetStringAsync("SampleModel", "en-US", "Greeting", TestContext.CancellationToken)).Value.Should().Be("Updated",
            "ReloadAsync is a valid no-op because every read already reflects the current database state");

        // Cancellation is honored on the store path.
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        async Task LookupAsync() => await store.GetStringAsync("SampleModel", "en-US", "Greeting", cancellation.Token);

        await ((Func<Task>)LookupAsync).Should().ThrowAsync<OperationCanceledException>();
    }

    /// <summary>
    /// Verifies that ef core store exception propagation and cancellation against real sql server.
    /// </summary>
    [TestMethod]
    public async Task EfCoreStore_ExceptionPropagationAndCancellation_AgainstRealSqlServerAsync() {
        var connectionString = RequireEnvironment();

        await using(var setup = new SqlConnection(connectionString)) {
            await setup.OpenAsync(TestContext.CancellationToken);
            await ExecuteAsync(setup, """
                IF OBJECT_ID(N'dbo.LocalizedStrings', N'U') IS NOT NULL DROP TABLE dbo.LocalizedStrings;
                IF OBJECT_ID(N'dbo.AuditRecords', N'U') IS NOT NULL DROP TABLE dbo.AuditRecords;
                IF OBJECT_ID(N'dbo.StringVersions', N'U') IS NOT NULL DROP TABLE dbo.StringVersions;
                IF OBJECT_ID(N'dbo.CatalogState', N'U') IS NOT NULL DROP TABLE dbo.CatalogState;
                    IF OBJECT_ID(N'dbo.StringNotes', N'U') IS NOT NULL DROP TABLE dbo.StringNotes;
                """, TestContext.CancellationToken);
        }

        var services = new ServiceCollection();
        services.AddEntityFrameworkLocalizationStore(connectionString);
        await using var provider = services.BuildServiceProvider();

        var factory = provider.GetRequiredService<IDbContextFactory<LocalizationDataContext>>();
        await using(var context = await factory.CreateDbContextAsync(TestContext.CancellationToken)) {
            await context.Database.EnsureCreatedAsync(TestContext.CancellationToken);
            await context.Set<LocalizedStringEntry>().AddRangeAsync(
                [
                    new LocalizedStringEntry(Guid.NewGuid(), "ExSet", "en-US", "Key", "Value"),
                    new LocalizedStringEntry(Guid.NewGuid(), "M1", "fr-FR", "Owner", "Alpha"),
                    new LocalizedStringEntry(Guid.NewGuid(), "M1", "fr-FR", "First", "1"),
                    new LocalizedStringEntry(Guid.NewGuid(), "M2", "fr-FR", "Owner", "Beta"),
                    new LocalizedStringEntry(Guid.NewGuid(), "M2", "fr-FR", "Second", "2"),
                ],
                TestContext.CancellationToken);
            await context.SaveChangesAsync(TestContext.CancellationToken);
        }

        var store = provider.GetRequiredService<ILocalizationStore>();
        var admin = provider.GetRequiredService<IResourceAdminStore>();

        // Governed writes report an existing key as a conflict, never as a silent overwrite.
        var duplicate = await admin.CreateEntryAsync(
            "ExSet",
            "en-US",
            "Key",
            "Duplicate-Value",
            new ResourceAdminOptions { Actor = "ef-core-runtime-test" },
            TestContext.CancellationToken);

        duplicate.Applied.Should().BeFalse("an existing key must be reported as a conflict");
        duplicate.Conflict.Should().NotBeNull();
        (await store.GetStringAsync("ExSet", "en-US", "Key", TestContext.CancellationToken)).Value.Should().Be("Value");

        // Cancellation is honored by the governed write path.
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        Func<Task> cancelledAdd = () => admin.CreateEntryAsync(
            "ExSet",
            "en-US",
            "Cancelled",
            "Never",
            new ResourceAdminOptions { Actor = "ef-core-runtime-test" },
            cancellation.Token);

        await cancelledAdd.Should().ThrowAsync<OperationCanceledException>();

        (await store.GetStringAsync("ExSet", "en-US", "Cancelled", TestContext.CancellationToken)).IsMissing().Should().BeTrue();

        // Culture-wide retrieval across multiple sets sharing a key merges (regression: the EF
        // store previously threw via ToDictionary instead of overwriting).
        var merged = await store.GetAllStringsForCultureAsync("fr-FR", TestContext.CancellationToken);
        merged.Keys.Should().BeEquivalentTo("Owner", "First", "Second");
        merged["First"].Value.Should().Be("1");
        merged["Second"].Value.Should().Be("2");
        _ownerCandidates.Should().Contain(merged["Owner"].Value);
    }

    /// <summary>
    /// Performs the require environment operation.
    /// </summary>
    /// <returns>The require environment text.</returns>
    private static string RequireEnvironment() {
        var value = Environment.GetEnvironmentVariable(SQLSERVER_CONNECTION_ENV);
        if(string.IsNullOrWhiteSpace(value)) {
            throw new AssertInconclusiveException($"set {SQLSERVER_CONNECTION_ENV} to a connection string to run the EF Core runtime test");
        }

        return value;
    }

    /// <summary>
    /// Performs the execute operation.
    /// </summary>
    /// <param name="connection">The connection.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task whose result is execute.</returns>
    private static async Task<int> ExecuteAsync(DbConnection connection, string commandText, CancellationToken cancellationToken) {
        await using var command = connection.CreateCommand();
        command.CommandText = commandText;
        return await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets or sets the MSTest execution context.
    /// </summary>
    public TestContext TestContext { get; set; } = null!;
}
