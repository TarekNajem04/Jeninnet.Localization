//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//

using Jeninnet.Assertions;

namespace Jeninnet.Localization.Reference.Shared.Tests;

/// <summary>
/// Contains the composition tests.
/// </summary>
[TestClass]
public sealed class CompositionTests {
    private static readonly string[] _knownProviderNames = [
        "Memory", "Json", "Xml", "ResX", "SQLite", "SqlServer", "PostgreSql", "MySql", "AzureTranslation", "GoogleTranslation"
    ];

    /// <summary>
    /// Verifies that json provider resolves through the full fallback chain.
    /// </summary>
    [TestMethod]
    public async Task JsonProvider_ResolvesThroughTheFullFallbackChainAsync() {
        using var temp = TestPaths.CreateLocalizationDirectory();
        await using var services = BuildComposition(ReferenceProviderNames.JSON, temp.Path);
        var localizer = services.GetRequiredService<IMessageLocalizer>();
        var emptyParameters = new Dictionary<string, object?>();

        var regionalNote = await localizer.LocalizeAsync(ReferenceKeys.DEMO_REGIONAL_NOTE, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        regionalNote.Should().Be(LocalizationContent.GetTemplates("ar")[ReferenceKeys.DEMO_REGIONAL_NOTE]);
        regionalNote.Should().NotBe(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_REGIONAL_NOTE]);

        var showcase = await localizer.LocalizeAsync(ReferenceKeys.DEMO_SHOWCASE, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        showcase.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_SHOWCASE]);

        var regionalDescription = await localizer.LocalizeAsync(ReferenceKeys.BOOK_ARABIAN_LOVE_POEMS_DESCRIPTION, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        regionalDescription.Should().Be(LocalizationContent.GetTemplates("ar-SY")[ReferenceKeys.BOOK_ARABIAN_LOVE_POEMS_DESCRIPTION]);

        var unregisteredCulture = await localizer.LocalizeAsync(ReferenceKeys.DEMO_SHOWCASE, emptyParameters, new CultureInfo("fr"), TestContext.CancellationToken);
        unregisteredCulture.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_SHOWCASE]);

        var missing = await localizer.LocalizeAsync(ReferenceKeys.DEMO_MISSING_EVERYWHERE, emptyParameters, new CultureInfo("en"), TestContext.CancellationToken);
        missing.Should().BeNull();
    }

    /// <summary>
    /// Verifies that xml provider resolves through the fallback chain.
    /// </summary>
    [TestMethod]
    public async Task XmlProvider_ResolvesThroughTheFallbackChainAsync() {
        using var temp = TestPaths.CreateLocalizationDirectory();
        await using var services = BuildComposition(ReferenceProviderNames.XML, temp.Path);
        var localizer = services.GetRequiredService<IMessageLocalizer>();
        var emptyParameters = new Dictionary<string, object?>();

        var regionalNote = await localizer.LocalizeAsync(ReferenceKeys.DEMO_REGIONAL_NOTE, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        regionalNote.Should().Be(LocalizationContent.GetTemplates("ar")[ReferenceKeys.DEMO_REGIONAL_NOTE]);

        var showcase = await localizer.LocalizeAsync(ReferenceKeys.DEMO_SHOWCASE, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        showcase.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_SHOWCASE]);

        var missing = await localizer.LocalizeAsync(ReferenceKeys.DEMO_MISSING_EVERYWHERE, emptyParameters, new CultureInfo("en"), TestContext.CancellationToken);
        missing.Should().BeNull();
    }

    /// <summary>
    /// Verifies that res XProvider resolves through the fallback chain.
    /// </summary>
    [TestMethod]
    public async Task ResXProvider_ResolvesThroughTheFallbackChainAsync() {
        await using var services = BuildComposition(ReferenceProviderNames.RES_X, string.Empty);
        var localizer = services.GetRequiredService<IMessageLocalizer>();
        var emptyParameters = new Dictionary<string, object?>();

        var english = await localizer.LocalizeAsync(ReferenceKeys.APPLICATION_TITLE, emptyParameters, new CultureInfo("en"), TestContext.CancellationToken);
        english.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.APPLICATION_TITLE]);

        var regionalNote = await localizer.LocalizeAsync(ReferenceKeys.DEMO_REGIONAL_NOTE, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        regionalNote.Should().Be(LocalizationContent.GetTemplates("ar")[ReferenceKeys.DEMO_REGIONAL_NOTE]);
        regionalNote.Should().NotBe(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_REGIONAL_NOTE]);

        var showcase = await localizer.LocalizeAsync(ReferenceKeys.DEMO_SHOWCASE, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        showcase.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_SHOWCASE]);

        var regionalDescription = await localizer.LocalizeAsync(ReferenceKeys.BOOK_ARABIAN_LOVE_POEMS_DESCRIPTION, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        regionalDescription.Should().Be(LocalizationContent.GetTemplates("ar-SY")[ReferenceKeys.BOOK_ARABIAN_LOVE_POEMS_DESCRIPTION]);

        var unregisteredCulture = await localizer.LocalizeAsync(ReferenceKeys.DEMO_SHOWCASE, emptyParameters, new CultureInfo("fr"), TestContext.CancellationToken);
        unregisteredCulture.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_SHOWCASE]);

        var missing = await localizer.LocalizeAsync(ReferenceKeys.DEMO_MISSING_EVERYWHERE, emptyParameters, new CultureInfo("en"), TestContext.CancellationToken);
        missing.Should().BeNull();
    }

    /// <summary>
    /// Verifies that sqlite provider resolves through the fallback chain.
    /// </summary>
    [TestMethod]
    public async Task SqliteProvider_ResolvesThroughTheFallbackChainAsync() {
        using var temp = TestPaths.CreateLocalizationDirectory();
        await using var services = BuildComposition(ReferenceProviderNames.SQLITE, temp.Path);
        var localizer = services.GetRequiredService<IMessageLocalizer>();
        var emptyParameters = new Dictionary<string, object?>();

        var english = await localizer.LocalizeAsync(ReferenceKeys.APPLICATION_TITLE, emptyParameters, new CultureInfo("en"), TestContext.CancellationToken);
        english.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.APPLICATION_TITLE]);

        var regionalNote = await localizer.LocalizeAsync(ReferenceKeys.DEMO_REGIONAL_NOTE, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        regionalNote.Should().Be(LocalizationContent.GetTemplates("ar")[ReferenceKeys.DEMO_REGIONAL_NOTE]);
        regionalNote.Should().NotBe(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_REGIONAL_NOTE]);

        var showcase = await localizer.LocalizeAsync(ReferenceKeys.DEMO_SHOWCASE, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        showcase.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_SHOWCASE]);

        var regionalDescription = await localizer.LocalizeAsync(ReferenceKeys.BOOK_ARABIAN_LOVE_POEMS_DESCRIPTION, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        regionalDescription.Should().Be(LocalizationContent.GetTemplates("ar-SY")[ReferenceKeys.BOOK_ARABIAN_LOVE_POEMS_DESCRIPTION]);

        var unregisteredCulture = await localizer.LocalizeAsync(ReferenceKeys.DEMO_SHOWCASE, emptyParameters, new CultureInfo("fr"), TestContext.CancellationToken);
        unregisteredCulture.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.DEMO_SHOWCASE]);

        var missing = await localizer.LocalizeAsync(ReferenceKeys.DEMO_MISSING_EVERYWHERE, emptyParameters, new CultureInfo("en"), TestContext.CancellationToken);
        missing.Should().BeNull();
    }

    /// <summary>
    /// Verifies that sqlite provider formats messages through the canonical pipeline.
    /// </summary>
    [TestMethod]
    public async Task SqliteProvider_FormatsMessagesThroughTheCanonicalPipelineAsync() {
        using var temp = TestPaths.CreateLocalizationDirectory();
        await using var services = BuildComposition(ReferenceProviderNames.SQLITE, temp.Path);
        var localizer = services.GetRequiredService<IMessageLocalizer>();
        var originalCulture = CultureInfo.CurrentCulture;

        try {
            // The canonical formatter substitutes values under the current culture, so pin it for a
            // deterministic expectation on any developer machine.
            CultureInfo.CurrentCulture = new CultureInfo(ReferenceCultures.DEFAULT_CULTURE);

            var orderMessage = await localizer.LocalizeAsync(
                ReferenceKeys.ORDER_PLACED_MESSAGE,
                new Dictionary<string, object?> { ["0"] = "ORD-0001", ["1"] = 2, ["2"] = 39.98m },
                new CultureInfo(ReferenceCultures.DEFAULT_CULTURE), TestContext.CancellationToken);

            var expected = string.Format(
                CultureInfo.GetCultureInfo(ReferenceCultures.DEFAULT_CULTURE),
                LocalizationContent.GetTemplates(ReferenceCultures.DEFAULT_CULTURE)[ReferenceKeys.ORDER_PLACED_MESSAGE],
                "ORD-0001",
                2,
                39.98m);
            orderMessage.Should().Be(expected, "The SQLite provider must feed the stored template unchanged into the canonical formatter.");
        }
        finally {
            CultureInfo.CurrentCulture = originalCulture;
        }

        CultureInfo.CurrentCulture.Should().Be(originalCulture);
    }

    /// <summary>
    /// Verifies that memory provider is ACulture agnostic single culture demonstration.
    /// </summary>
    [TestMethod]
    public async Task MemoryProvider_IsACultureAgnosticSingleCultureDemonstrationAsync() {
        await using var services = BuildComposition(ReferenceProviderNames.MEMORY, string.Empty);
        var localizer = services.GetRequiredService<IMessageLocalizer>();
        var emptyParameters = new Dictionary<string, object?>();

        var regionalNote = await localizer.LocalizeAsync(ReferenceKeys.DEMO_REGIONAL_NOTE, emptyParameters, new CultureInfo("ar-SY"), TestContext.CancellationToken);
        regionalNote.Should().Be(LocalizationContent.GetTemplates(ReferenceCultures.DEFAULT_CULTURE)[ReferenceKeys.DEMO_REGIONAL_NOTE]);
    }

    /// <summary>
    /// Verifies that bridge string localizer resolves from the store under current ui culture.
    /// </summary>
    [TestMethod]
    public void BridgeStringLocalizer_ResolvesFromTheStoreUnderCurrentUiCulture() {
        using var temp = TestPaths.CreateLocalizationDirectory();
        var originalCulture = CultureInfo.CurrentUICulture;

        try {
            CultureInfo.CurrentUICulture = new CultureInfo("ar");
            using var services = BuildComposition(ReferenceProviderNames.JSON, temp.Path);
            var localizer = services.GetRequiredService<IStringLocalizer<Book>>();

            var title = localizer[ReferenceKeys.BOOK_PROPHET_TITLE];
            title.ResourceNotFound.Should().BeFalse();
            title.Value.Should().Be(LocalizationContent.GetTemplates("ar")[ReferenceKeys.BOOK_PROPHET_TITLE]);

            var missing = localizer[ReferenceKeys.DEMO_MISSING_EVERYWHERE];
            missing.ResourceNotFound.Should().BeTrue();
            missing.Value.Should().Contain("MISSING");
        }
        finally {
            CultureInfo.CurrentUICulture = originalCulture;
        }

        CultureInfo.CurrentUICulture.Should().Be(originalCulture);
    }

    /// <summary>
    /// Verifies that localized validation formats messages from the canonical pipeline.
    /// </summary>
    [TestMethod]
    public void LocalizedValidation_FormatsMessagesFromTheCanonicalPipeline() {
        using var temp = TestPaths.CreateLocalizationDirectory();
        using var services = BuildComposition(ReferenceProviderNames.JSON, temp.Path);
        var originalCulture = CultureInfo.CurrentUICulture;

        try {
            CultureInfo.CurrentUICulture = new CultureInfo("ar");

            var missingBookRequest = new CreateOrderRequest { Quantity = 2 };
            var missingBookResults = new List<ValidationResult>();
            var missingBookValid = Validator.TryValidateObject(
                missingBookRequest,
                new ValidationContext(missingBookRequest, services, null),
                missingBookResults,
                validateAllProperties: true);
            missingBookValid.Should().BeFalse();
            missingBookResults.Single().ErrorMessage.Should().Be(LocalizationContent.GetTemplates("ar")[ReferenceKeys.BOOK_REQUIRED_VALIDATION]);

            var outOfRangeRequest = new CreateOrderRequest { BookId = "book-001", Quantity = 0 };
            var outOfRangeResults = new List<ValidationResult>();
            var outOfRangeValid = Validator.TryValidateObject(
                outOfRangeRequest,
                new ValidationContext(outOfRangeRequest, services, null),
                outOfRangeResults,
                validateAllProperties: true);
            outOfRangeValid.Should().BeFalse();
            outOfRangeResults.Single().ErrorMessage.Should().Be(string.Format(CultureInfo.InvariantCulture, LocalizationContent.GetTemplates("ar")[ReferenceKeys.QUANTITY_RANGE_VALIDATION], OrderLimits.MIN_QUANTITY, OrderLimits.MAX_QUANTITY));
        }
        finally {
            CultureInfo.CurrentUICulture = originalCulture;
        }
    }

    /// <summary>
    /// Verifies that register reference store can be is disabled.
    /// </summary>
    [TestMethod]
    public void RegisterReferenceStore_CanBeDisabled() {
        using var services = BuildComposition(ReferenceProviderNames.JSON, string.Empty, registerStore: false);

        Func<ILocalizationStore> act = services.GetRequiredService<ILocalizationStore>;
        act.Should().ThrowExactly<InvalidOperationException>();
    }

    /// <summary>
    /// Verifies that add reference localization provider rejects unknown provider.
    /// </summary>
    [TestMethod]
    public void AddReferenceLocalizationProvider_RejectsUnknownProvider() {
        Action act = () => new ServiceCollection().AddReferenceLocalizationProvider(options => options.Provider = "Bogus");
        act.Should().ThrowExactly<ArgumentException>();
    }

    /// <summary>
    /// Verifies that every translation provider requires an api key.
    /// </summary>
    [TestMethod]
    public void EveryTranslationProvider_RequiresAnApiKey() {
        var expectedKeys = new Dictionary<string, string>(StringComparer.Ordinal) {
            [ReferenceProviderNames.AZURE_TRANSLATION] = "ReferenceLocalization:AzureTranslation:ApiKey",
            [ReferenceProviderNames.GOOGLE_TRANSLATION] = "ReferenceLocalization:GoogleTranslation:ApiKey",
        };

        foreach(var (provider, key) in expectedKeys) {
            Action act = () => new ServiceCollection().AddReferenceLocalizationProvider(options => options.Provider = provider);
            var exception = act.Should().ThrowExactly<InvalidOperationException>().Which;

            exception.Message.Contains(key, StringComparison.Ordinal).Should().BeTrue(provider);
        }
    }

    /// <summary>
    /// Verifies that translation providers register exactly one provider when an api key is configured.
    /// </summary>
    [TestMethod]
    public void TranslationProviders_RegisterExactlyOneProvider_WhenAnApiKeyIsConfigured() {
        using var azure = BuildComposition(ReferenceProviderNames.AZURE_TRANSLATION, string.Empty, translationApiKey: "placeholder-key");
        using var google = BuildComposition(ReferenceProviderNames.GOOGLE_TRANSLATION, string.Empty, translationApiKey: "placeholder-key");

        var azureProviders = azure.GetServices<IInnerMessageProvider>().ToArray();
        azureProviders.Should().HaveCount(1);
        azureProviders[0].Should().BeAssignableTo<AzureTranslationProvider>();

        var googleProviders = google.GetServices<IInnerMessageProvider>().ToArray();
        googleProviders.Should().HaveCount(1);
        googleProviders[0].Should().BeAssignableTo<GoogleTranslationProvider>();
    }

    /// <summary>
    /// Verifies that translation providers configuration shape drives the production registration.
    /// </summary>
    [TestMethod]
    public void TranslationProviders_ConfigurationShape_DrivesTheProductionRegistration() {
        using var azure = BuildComposition(
            ReferenceProviderNames.AZURE_TRANSLATION,
            string.Empty,
            options => {
                options.AzureTranslation.ApiKey = "placeholder-key";
                options.AzureTranslation.Region = "global";
                options.AzureTranslation.FromLanguage = "en";
            });
        using var google = BuildComposition(
            ReferenceProviderNames.GOOGLE_TRANSLATION,
            string.Empty,
            options => {
                options.GoogleTranslation.ApiKey = "placeholder-key";
                options.GoogleTranslation.Endpoint = "https://translation.googleapis.com/language/translate/v2";
            });

        var azureProvider = azure.GetRequiredService<IInnerMessageProvider>();
        var googleProvider = google.GetRequiredService<IInnerMessageProvider>();

        azureProvider.Should().BeAssignableTo<AzureTranslationProvider>();
        googleProvider.Should().BeAssignableTo<GoogleTranslationProvider>();

        // Azure participates in the capability model; Google honestly reports none.
        var azureCapabilities = azureProvider as IProviderCapabilities;
        azureCapabilities.Should().NotBeNull();
        azureCapabilities!.Supports(ProviderFeatures.Caching).Should().BeTrue();
        ((IProviderCapabilities)googleProvider).Supports(ProviderFeatures.Caching).Should().BeFalse();
    }

    /// <summary>
    /// Verifies that translation providers resolve deterministically without an external service.
    /// </summary>
    [TestMethod]
    public async Task TranslationProviders_ResolveDeterministicallyWithoutAnExternalServiceAsync() {
        await using var azure = BuildComposition(ReferenceProviderNames.AZURE_TRANSLATION, string.Empty, translationApiKey: "placeholder-key");
        await using var google = BuildComposition(ReferenceProviderNames.GOOGLE_TRANSLATION, string.Empty, translationApiKey: "placeholder-key");

        var azureProvider = azure.GetRequiredService<IInnerMessageProvider>();
        var googleProvider = google.GetRequiredService<IInnerMessageProvider>();

        // Invariant-culture lookups resolve to null without any HTTP work (production contract).
        (await azureProvider.GetMessageTemplateAsync(ReferenceKeys.CATALOG_HEADING, CultureInfo.InvariantCulture, CancellationToken.None)).Should().BeNull("Azure invariant culture must resolve to null without a call.");
        (await googleProvider.GetMessageTemplateAsync(ReferenceKeys.CATALOG_HEADING, CultureInfo.InvariantCulture, CancellationToken.None)).Should().BeNull("Google invariant culture must resolve to null without a call.");

        // A pre-cancelled request faults with OperationCanceledException before any HTTP work.
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        await ((Func<Task>)(() =>
            azureProvider.GetMessageTemplateAsync(ReferenceKeys.CATALOG_HEADING, new CultureInfo("ar"), cancelled.Token).AsTask())).Should().ThrowExactlyAsync<OperationCanceledException>();
        await ((Func<Task>)(() =>
            googleProvider.GetMessageTemplateAsync(ReferenceKeys.CATALOG_HEADING, new CultureInfo("ar"), cancelled.Token).AsTask())).Should().ThrowExactlyAsync<OperationCanceledException>();
    }

    /// <summary>
    /// Verifies that reference localization options keeps json as the unchanged default selection.
    /// </summary>
    [TestMethod]
    public void ReferenceLocalizationOptions_KeepsJsonAsTheUnchangedDefaultSelection() {
        var options = new ReferenceLocalizationOptions();

        options.Provider.Should().Be(ReferenceProviderNames.JSON);
        ReferenceProviderNames.CredentialGatedProviders.Should().NotContain(options.Provider);
    }

    /// <summary>
    /// Verifies that every server provider requires AConnection string.
    /// </summary>
    [TestMethod]
    public void EveryServerProvider_RequiresAConnectionString() {
        var expectedKeys = new Dictionary<string, string>(StringComparer.Ordinal) {
            [ReferenceProviderNames.SQL_SERVER] = "ReferenceLocalization:SqlServer:ConnectionString",
            [ReferenceProviderNames.POSTGRE_SQL] = "ReferenceLocalization:PostgreSql:ConnectionString",
            [ReferenceProviderNames.MY_SQL] = "ReferenceLocalization:MySql:ConnectionString",
        };

        foreach(var (provider, key) in expectedKeys) {
            Action act = () => new ServiceCollection().AddReferenceLocalizationProvider(options => options.Provider = provider);
            var exception = act.Should().ThrowExactly<InvalidOperationException>().Which;

            exception.Message.Should().Contain(key, provider);
        }
    }

    /// <summary>
    /// Verifies that reference provider names partition every known provider without overlap.
    /// </summary>
    [TestMethod]
    public void ReferenceProviderNames_PartitionEveryKnownProviderWithoutOverlap() {
        var supported = ReferenceProviderNames.SupportedProviders;
        var gated = ReferenceProviderNames.InfrastructureGatedProviders;
        var credentialGated = ReferenceProviderNames.CredentialGatedProviders;
        var deferred = ReferenceProviderNames.DeferredProviders;

        supported.Concat(gated).Concat(credentialGated).Concat(deferred).Should().BeEquivalentTo(_knownProviderNames);

        supported.Intersect(gated, StringComparer.Ordinal).Should().BeEmpty("Build-safe and infrastructure-gated names must not overlap.");
        supported.Intersect(credentialGated, StringComparer.Ordinal).Should().BeEmpty("Build-safe and credential-gated names must not overlap.");
        supported.Intersect(deferred, StringComparer.Ordinal).Should().BeEmpty("Build-safe and deferred names must not overlap.");
        gated.Intersect(credentialGated, StringComparer.Ordinal).Should().BeEmpty("Infrastructure-gated and credential-gated names must not overlap.");
        gated.Intersect(deferred, StringComparer.Ordinal).Should().BeEmpty("Infrastructure-gated and deferred names must not overlap.");
        credentialGated.Intersect(deferred, StringComparer.Ordinal).Should().BeEmpty("Credential-gated and deferred names must not overlap.");
    }

    /// <summary>
    /// Verifies that add reference localization provider rejects ASecond registration.
    /// </summary>
    [TestMethod]
    public void AddReferenceLocalizationProvider_RejectsASecondRegistration() {
        using var temp = TestPaths.CreateLocalizationDirectory();
        var services = new ServiceCollection();
        services.AddReferenceLocalizationProvider(options => {
            options.Provider = ReferenceProviderNames.JSON;
            options.ContentRootPath = temp.Path;
        });

        Action act = () => services.AddReferenceLocalizationProvider(options => {
            options.Provider = ReferenceProviderNames.JSON;
            options.ContentRootPath = temp.Path;
        });
        act.Should().ThrowExactly<InvalidOperationException>();
    }

    /// <summary>
    /// Verifies that add reference localization provider rejects pre registered provider.
    /// </summary>
    [TestMethod]
    public void AddReferenceLocalizationProvider_RejectsPreRegisteredProvider() {
        using var temp = TestPaths.CreateLocalizationDirectory();
        var services = new ServiceCollection();
        services.AddMemoryLocalization(LocalizationContent.GetTemplates(ReferenceCultures.DEFAULT_CULTURE));

        Action act = () => services.AddReferenceLocalizationProvider(options => {
            options.Provider = ReferenceProviderNames.JSON;
            options.ContentRootPath = temp.Path;
        });
        act.Should().ThrowExactly<InvalidOperationException>();
    }

    /// <summary>
    /// Builds composition.
    /// </summary>
    /// <param name="provider">The provider.</param>
    /// <param name="contentRootPath">The content root path.</param>
    /// <param name="registerStore">The register store.</param>
    /// <param name="translationApiKey">The translation api key.</param>
    /// <returns>The composition result.</returns>
    private static ServiceProvider BuildComposition(
        string provider,
        string contentRootPath,
        bool registerStore = true,
        string? translationApiKey = null) {
        var services = new ServiceCollection();
        services.AddReferenceLocalizationProvider(options => {
            options.Provider = provider;
            if(!string.IsNullOrEmpty(contentRootPath)) {
                options.ContentRootPath = contentRootPath;
                options.SqliteDataDirectory = Path.Combine(contentRootPath, "Data");
            }

            options.RegisterReferenceStore = registerStore;

            if(!string.IsNullOrEmpty(translationApiKey)) {
                options.AzureTranslation.ApiKey = translationApiKey;
                options.GoogleTranslation.ApiKey = translationApiKey;
            }
        });

        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Builds composition.
    /// </summary>
    /// <param name="provider">The provider.</param>
    /// <param name="contentRootPath">The content root path.</param>
    /// <param name="configure">The delegate that configures the options.</param>
    /// <returns>The composition result.</returns>
    private static ServiceProvider BuildComposition(
        string provider,
        string contentRootPath,
        Action<ReferenceLocalizationOptions> configure) {
        var services = new ServiceCollection();
        services.AddReferenceLocalizationProvider(options => {
            options.Provider = provider;
            if(!string.IsNullOrEmpty(contentRootPath)) {
                options.ContentRootPath = contentRootPath;
                options.SqliteDataDirectory = Path.Combine(contentRootPath, "Data");
            }

            configure(options);
        });

        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Gets or sets the MSTest execution context.
    /// </summary>
    public TestContext TestContext { get; set; } = null!;
}
