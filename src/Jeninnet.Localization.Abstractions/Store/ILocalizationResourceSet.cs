//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//
namespace Jeninnet.Localization.Abstractions.Store;

/// <summary>
/// Represents a set of localized strings for a specific culture.
/// </summary>
public interface ILocalizationResourceSet {
    /// <summary>
    /// Gets the name of the resource set.
    /// </summary>
    string ResourceSet { get; }

    /// <summary>
    /// Gets the culture code of the resource set.
    /// </summary>
    string Culture { get; }

    /// <summary>
    /// Returns the culture as a <see cref="CultureInfo"/> object.
    /// </summary>
    /// <returns>
    /// The <see cref="CultureInfo"/> corresponding to the resource set's <see cref="Culture"/>.
    /// </returns>
    CultureInfo GetCultureInfo();

    /// <summary>
    /// Retrieves a localized string by its key.
    /// </summary>
    /// <param name="name">The key name of the localized string.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the <see cref="LocalizedStringEntry"/>
    /// for the specified key.
    /// </returns>
    Task<LocalizedStringEntry> GetStringAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all localized string entries in the resource set.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains a dictionary mapping each localized string key
    /// to its corresponding <see cref="LocalizedStringEntry"/>.
    /// </returns>
    Task<IReadOnlyDictionary<string, LocalizedStringEntry>> GetAllStringsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Attempts to retrieve a localized string by its key.
    /// </summary>
    /// <param name="name">The key name of the localized string.</param>
    /// <param name="entry">
    /// When this method returns, contains the <see cref="LocalizedStringEntry"/> corresponding to the specified key if found; otherwise, <see langword="null"/>.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the localized string entry was found; otherwise, <see langword="false"/>.
    /// </returns>
    bool TryGetString(string name, [NotNullWhen(true)] out LocalizedStringEntry? entry);

}
