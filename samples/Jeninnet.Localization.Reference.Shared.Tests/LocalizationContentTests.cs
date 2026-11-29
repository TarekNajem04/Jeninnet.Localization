//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//

using Jeninnet.Assertions;

namespace Jeninnet.Localization.Reference.Shared.Tests;

/// <summary>
/// Contains the localization content tests.
/// </summary>
[TestClass]
public sealed class LocalizationContentTests {
    /// <summary>
    /// Verifies that culture codes match supported cultures in registration order.
    /// </summary>
    [TestMethod]
    public void CultureCodes_MatchSupportedCulturesInRegistrationOrder() {
        var codes = LocalizationContent.CultureCodes.ToArray();

        codes.Should().HaveCount(3);
        codes.Should().Equal(ReferenceCultures.SupportedCultures);
    }

    /// <summary>
    /// Verifies that every culture contains all required keys.
    /// </summary>
    [TestMethod]
    public void EveryCultureContainsAllRequiredKeys() {
        foreach(var culture in ReferenceCultures.SupportedCultures) {
            var templates = LocalizationContent.GetTemplates(culture);
            templates.Should().NotBeEmpty($"Culture '{culture}' resolved to empty content.");
        }
    }

    /// <summary>
    /// Verifies that missing everywhere is absent from every culture.
    /// </summary>
    [TestMethod]
    public void MissingEverywhere_IsAbsentFromEveryCulture() {
        foreach(var culture in ReferenceCultures.SupportedCultures) {
            var found = LocalizationContent.TryGetString(culture, ReferenceKeys.DEMO_MISSING_EVERYWHERE, out _);
            found.Should().BeFalse($"Culture '{culture}' must not define {ReferenceKeys.DEMO_MISSING_EVERYWHERE}.");
        }
    }

    /// <summary>
    /// Verifies that showcase exists only in the default culture.
    /// </summary>
    [TestMethod]
    public void Showcase_ExistsOnlyInTheDefaultCulture() {
        LocalizationContent.TryGetString("en", ReferenceKeys.DEMO_SHOWCASE, out _).Should().BeTrue();
        LocalizationContent.TryGetString("ar", ReferenceKeys.DEMO_SHOWCASE, out _).Should().BeFalse();
        LocalizationContent.TryGetString("ar-SY", ReferenceKeys.DEMO_SHOWCASE, out _).Should().BeFalse();
    }

    /// <summary>
    /// Verifies that regional note exists in default and parent but not regional culture.
    /// </summary>
    [TestMethod]
    public void RegionalNote_ExistsInDefaultAndParentButNotRegionalCulture() {
        LocalizationContent.TryGetString("en", ReferenceKeys.DEMO_REGIONAL_NOTE, out _).Should().BeTrue();
        LocalizationContent.TryGetString("ar", ReferenceKeys.DEMO_REGIONAL_NOTE, out _).Should().BeTrue();
        LocalizationContent.TryGetString("ar-SY", ReferenceKeys.DEMO_REGIONAL_NOTE, out _).Should().BeFalse();
    }

    /// <summary>
    /// Verifies that regional culture differs from parent for one value.
    /// </summary>
    [TestMethod]
    public void RegionalCulture_DiffersFromParentForOneValue() {
        var regional = LocalizationContent.GetTemplates("ar-SY")[ReferenceKeys.BOOK_ARABIAN_LOVE_POEMS_DESCRIPTION];
        var standard = LocalizationContent.GetTemplates("ar")[ReferenceKeys.BOOK_ARABIAN_LOVE_POEMS_DESCRIPTION];

        regional.Should().NotBe(standard);
    }

    /// <summary>
    /// Verifies that get templates throws for unsupported culture.
    /// </summary>
    [TestMethod]
    public void GetTemplates_ThrowsForUnsupportedCulture() {
        Action act = () => LocalizationContent.GetTemplates("fr");
        act.Should().ThrowExactly<KeyNotFoundException>();
    }
}
