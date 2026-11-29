//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//
namespace Jeninnet.Localization.Core.Localization;

/// <summary>
/// Represents a read-only fallback localization resource set that always returns missing entries.
/// This is used when no localized resources are found in the underlying store.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="EmptyLocalizationResourceSet"/> class.
/// </remarks>
/// <param name="resourceSet">The resource set name.</param>
/// <param name="culture">The culture identifier.</param>
public class EmptyLocalizationResourceSet(string resourceSet, string culture) : ILocalizationResourceSet {
    /// <inheritdoc/>
    public string ResourceSet { get; } = resourceSet;

    /// <inheritdoc/>
    public string Culture { get; } = culture;

    /// <inheritdoc/>
    public CultureInfo GetCultureInfo() => new(Culture);

    /// <inheritdoc/>
    public Task<LocalizedStringEntry> GetStringAsync(string name, CancellationToken cancellationToken = default) =>
        Task.FromResult(LocalizedStringEntry.Missing(ResourceSet, Culture, name));

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, LocalizedStringEntry>> GetAllStringsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyDictionary<string, LocalizedStringEntry>>(new Dictionary<string, LocalizedStringEntry>());

    /// <inheritdoc/>
    public bool TryGetString(string name, [NotNullWhen(true)] out LocalizedStringEntry? entry) {
        entry = null;
        return false;
    }
}
