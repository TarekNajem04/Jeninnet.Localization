//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//

using Jeninnet.Assertions;

namespace Jeninnet.Localization.Reference.Shared.Tests;

#pragma warning disable CS0618 // These tests verify the immutable reference store rejects raw CRUD; the obsolete surface is exercised by design here.

/// <summary>
/// Contains the reference resource set store tests.
/// </summary>
[TestClass]
public sealed class ReferenceResourceSetStoreTests {
    private readonly ReferenceResourceSetStore _store = new();

    /// <summary>
    /// Verifies that get resource set async resolves supported cultures and rejects others.
    /// </summary>
    [TestMethod]
    public async Task GetResourceSetAsync_ResolvesSupportedCulturesAndRejectsOthersAsync() {
        var en = await _store.GetResourceSetAsync(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET, "en", TestContext.CancellationToken);
        en.Should().NotBeNull();
        en!.ResourceSet.Should().Be(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET);
        en.Culture.Should().Be("en");

        var unsupported = await _store.GetResourceSetAsync(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET, "fr", TestContext.CancellationToken);
        unsupported.Should().BeNull();
    }

    /// <summary>
    /// Verifies that try get resource set on demand for any resource set name.
    /// </summary>
    [TestMethod]
    public void TryGetResourceSet_OnDemandForAnyResourceSetName() {
        var found = _store.TryGetResourceSet("Any.Resource.Set.Name", "ar-SY", out var set);

        found.Should().BeTrue();
        set.Should().NotBeNull();
        set!.ResourceSet.Should().Be("Any.Resource.Set.Name");
        set.Culture.Should().Be("ar-SY");
    }

    /// <summary>
    /// Verifies that get set string async returns content or missing deterministically.
    /// </summary>
    [TestMethod]
    public async Task GetSetStringAsync_ReturnsContentOrMissingDeterministicallyAsync() {
        var set = await _store.GetResourceSetAsync(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET, "en", TestContext.CancellationToken)
            ?? throw new InvalidOperationException("Expected an 'en' resource set.");

        var found = await set.GetStringAsync(ReferenceKeys.BOOK_PROPHET_TITLE, TestContext.CancellationToken);
        found.IsMissing().Should().BeFalse();
        found.Value.Should().Be(LocalizationContent.GetTemplates("en")[ReferenceKeys.BOOK_PROPHET_TITLE]);
        found.ResourceSet.Should().Be(set.ResourceSet);
        found.Culture.Should().Be("en");

        var regionalSet = await _store.GetResourceSetAsync(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET, "ar-SY", TestContext.CancellationToken)
            ?? throw new InvalidOperationException("Expected an 'ar-SY' resource set.");
        var regional = await regionalSet.GetStringAsync(ReferenceKeys.DEMO_REGIONAL_NOTE, TestContext.CancellationToken);
        regional.IsMissing().Should().BeTrue();
        regional.ToString().Should().Be($"[MISSING:{ReferenceKeys.DEMO_REGIONAL_NOTE}]");
    }

    /// <summary>
    /// Verifies that get string async entry ids are stable across lookups.
    /// </summary>
    [TestMethod]
    public async Task GetStringAsync_EntryIdsAreStableAcrossLookupsAsync() {
        var first = await _store.GetStringAsync(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET, "ar", ReferenceKeys.BOOK_CAIRO_TRILOGY_TITLE, TestContext.CancellationToken);
        var second = await _store.GetStringAsync(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET, "ar", ReferenceKeys.BOOK_CAIRO_TRILOGY_TITLE, TestContext.CancellationToken);

        second.Id.Should().Be(first.Id);
    }

    /// <summary>
    /// Verifies that get string async returns missing for unknown culture.
    /// </summary>
    [TestMethod]
    public async Task GetStringAsync_ReturnsMissingForUnknownCultureAsync() {
        var entry = await _store.GetStringAsync(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET, "fr", ReferenceKeys.BOOK_PROPHET_TITLE, TestContext.CancellationToken);

        entry.IsMissing().Should().BeTrue();
    }

    /// <summary>
    /// Verifies that get all strings async reflects the culture content.
    /// </summary>
    [TestMethod]
    public async Task GetAllStringsAsync_ReflectsTheCultureContentAsync() {
        var entries = await _store.GetAllStringsAsync("Any.Resource.Set", "ar-SY", TestContext.CancellationToken);

        entries.Should().HaveCount(LocalizationContent.GetTemplates("ar-SY").Count);
        entries[ReferenceKeys.APPLICATION_TITLE].Value.Should().Be(LocalizationContent.GetTemplates("ar-SY")[ReferenceKeys.APPLICATION_TITLE]);
    }

    /// <summary>
    /// Verifies that get all strings for culture async reflects the culture content.
    /// </summary>
    [TestMethod]
    public async Task GetAllStringsForCultureAsync_ReflectsTheCultureContentAsync() {
        var entries = await _store.GetAllStringsForCultureAsync("en", TestContext.CancellationToken);

        entries.Should().HaveCount(LocalizationContent.GetTemplates("en").Count);
    }

    /// <summary>
    /// Verifies that get supported cultures async matches supported cultures in order.
    /// </summary>
    [TestMethod]
    public async Task GetSupportedCulturesAsync_MatchesSupportedCulturesInOrderAsync() {
        var cultures = await _store.GetSupportedCulturesAsync(TestContext.CancellationToken);

        cultures.Should().Equal(ReferenceCultures.SupportedCultures);
    }

    /// <summary>
    /// Verifies that reload async completes without mutation.
    /// </summary>
    [TestMethod]
    public async Task ReloadAsync_CompletesWithoutMutationAsync() {
        await _store.ReloadAsync(TestContext.CancellationToken);
        (await _store.GetAllStringsForCultureAsync("en", TestContext.CancellationToken)).Should().HaveCount(LocalizationContent.GetTemplates("en").Count);
    }

    /// <summary>
    /// Verifies that set mutation methods throw not is supported.
    /// </summary>
    [TestMethod]
    public async Task SetMutationMethods_ThrowNotSupportedAsync() {
        var set = await _store.GetResourceSetAsync(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET, "en", TestContext.CancellationToken)
            ?? throw new InvalidOperationException("Expected an 'en' resource set.");
        var entry = await set.GetStringAsync(ReferenceKeys.APPLICATION_TITLE, TestContext.CancellationToken);
        LocalizedStringEntry[] entries = [entry];

        await ((Func<Task>)(() => set.AddAsync(entry, TestContext.CancellationToken))).Should().ThrowExactlyAsync<NotSupportedException>();
        await ((Func<Task>)(() => set.AddAsync(entries, TestContext.CancellationToken))).Should().ThrowExactlyAsync<NotSupportedException>();
        await ((Func<Task>)(() => set.UpdateAsync(entry, TestContext.CancellationToken))).Should().ThrowExactlyAsync<NotSupportedException>();
        await ((Func<Task>)(() => set.UpdateAsync(entries, TestContext.CancellationToken))).Should().ThrowExactlyAsync<NotSupportedException>();
        await ((Func<Task>)(() => set.DeleteAsync(entry, TestContext.CancellationToken))).Should().ThrowExactlyAsync<NotSupportedException>();
        await ((Func<Task>)(() => set.DeleteAsync(entries, TestContext.CancellationToken))).Should().ThrowExactlyAsync<NotSupportedException>();
    }

    /// <summary>
    /// Verifies that get culture info matches the set culture.
    /// </summary>
    [TestMethod]
    public async Task GetCultureInfo_MatchesTheSetCultureAsync() {
        var set = await _store.GetResourceSetAsync(ReferenceResourceSetStore.DEFAULT_RESOURCE_SET, "ar-SY", TestContext.CancellationToken)
            ?? throw new InvalidOperationException("Expected an 'ar-SY' resource set.");

        set.GetCultureInfo().Should().Be(new CultureInfo("ar-SY"));
    }

    /// <summary>
    /// Gets or sets the MSTest execution context.
    /// </summary>
    public TestContext TestContext { get; set; } = null!;
}
