//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//
namespace Jeninnet.Localization.Tests;

/// <summary>
/// Contains the empty localization resource set tests.
/// </summary>
[TestClass]
public sealed class EmptyLocalizationResourceSetTests {
    private const string RESOURCE_SET = "MissingResourceSet";
    private const string CULTURE = "en-US";

    /// <summary>
    /// Verifies that resource set exposes configured name and culture.
    /// </summary>
    [TestMethod]
    public void ResourceSet_ExposesConfiguredNameAndCulture() {
        var resourceSet = CreateResourceSet();

        resourceSet.ResourceSet.Should().Be(RESOURCE_SET);
        resourceSet.Culture.Should().Be(CULTURE);
        resourceSet.GetCultureInfo().Name.Should().Be(CULTURE);
    }

    /// <summary>
    /// Verifies that get string async returns missing entry.
    /// </summary>
    [TestMethod]
    public async Task GetStringAsync_ReturnsMissingEntryAsync() {
        var resourceSet = CreateResourceSet();

        var result = await resourceSet.GetStringAsync("MissingKey", CancellationToken.None);

        result.ResourceSet.Should().Be(RESOURCE_SET);
        result.Culture.Should().Be(CULTURE);
        result.Name.Should().Be("MissingKey");
        result.Value.Should().Be("[MISSING:MissingKey]");
        result.ResourceNotFound.Should().BeTrue();
    }

    /// <summary>
    /// Verifies that get all strings async returns empty dictionary.
    /// </summary>
    [TestMethod]
    public async Task GetAllStringsAsync_ReturnsEmptyDictionaryAsync() {
        var resourceSet = CreateResourceSet();

        var result = await resourceSet.GetAllStringsAsync(CancellationToken.None);

        result.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that try get string returns false and null entry.
    /// </summary>
    [TestMethod]
    public void TryGetString_ReturnsFalseAndNullEntry() {
        var resourceSet = CreateResourceSet();

        var found = resourceSet.TryGetString("MissingKey", out var entry);

        found.Should().BeFalse();
        entry.Should().BeNull();
    }

    /// <summary>
    /// Creates resource set.
    /// </summary>
    /// <returns>The resource set result.</returns>
    private static EmptyLocalizationResourceSet CreateResourceSet() => new(RESOURCE_SET, CULTURE);

    /// <summary>
    /// Gets or sets the MSTest execution context.
    /// </summary>
    public TestContext TestContext { get; set; } = null!;
}
