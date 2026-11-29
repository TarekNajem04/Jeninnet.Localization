//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//
namespace Jeninnet.Localization.Sample.AdminAuthorization;

/// <summary>
/// The request body for one governed entry creation.
/// </summary>
/// <param name="Value">The message template to persist.</param>
public sealed record EntryRequest(string Value);
