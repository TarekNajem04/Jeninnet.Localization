//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Jeninnet.Localization.Abstractions.Store;

namespace Jeninnet.Localization.Sample.AdminAuthorization;

/// <summary>
/// In-memory governed store used only by the sample's self-test. It implements the same
/// <see cref="IResourceAdminStore"/> contract as the production EF Core store so the authorization
/// recipe runs without SQL Server. It is not a production store: it is process-local, has no
/// database transaction, and does not persist anything.
/// </summary>
internal sealed class DemoResourceAdminStore : IResourceAdminStore {
    private readonly Lock _sync = new();
    private readonly Dictionary<EntryKey, Entry> _entries = [];
    private readonly Dictionary<NoteKey, Note> _notes = [];

    /// <inheritdoc/>
    public bool SupportsAdministration => true;

    /// <inheritdoc/>
    public event EventHandler<ResourceAdminAuditEventArgs>? Audited;

    /// <inheritdoc/>
    public Task<ILocalizationResourceSet?> GetResourceSetAsync(string resourceSet, string culture, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        lock(_sync) {
            return Task.FromResult(HasEntries(resourceSet, culture)
                ? (ILocalizationResourceSet?)new DemoResourceSet(this, resourceSet, culture)
                : null);
        }
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ILocalizationResourceSet>> GetResourceSetsAsync(string culture, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        lock(_sync) {
            IReadOnlyList<ILocalizationResourceSet> sets = [.. _entries.Keys
                .Where(key => key.Culture == culture)
                .Select(static key => key.ResourceSet)
                .Distinct(StringComparer.Ordinal)
                .Select(set => (ILocalizationResourceSet)new DemoResourceSet(this, set, culture))];
            return Task.FromResult(sets);
        }
    }

    /// <inheritdoc/>
    public bool TryGetResourceSet(string resourceSet, string culture, [NotNullWhen(true)] out ILocalizationResourceSet? localizationResourceSet) {
        lock(_sync) {
            if(HasEntries(resourceSet, culture)) {
                localizationResourceSet = new DemoResourceSet(this, resourceSet, culture);
                return true;
            }
        }

        localizationResourceSet = null;
        return false;
    }

    /// <inheritdoc/>
    public Task<LocalizedStringEntry> GetStringAsync(string resourceSet, string culture, string name, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        lock(_sync) {
            return Task.FromResult(FindEntry(resourceSet, culture, name) is { } entry
                ? new LocalizedStringEntry(entry.Id, resourceSet, culture, name, entry.Value)
                : LocalizedStringEntry.Missing(resourceSet, culture, name));
        }
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, LocalizedStringEntry>> GetAllStringsAsync(string resourceSet, string culture, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        lock(_sync) {
            IReadOnlyDictionary<string, LocalizedStringEntry> result = _entries
                .Where(pair => pair.Key.ResourceSet == resourceSet && pair.Key.Culture == culture)
                .ToDictionary(
                    static pair => pair.Key.Name,
                    pair => new LocalizedStringEntry(pair.Value.Id, resourceSet, culture, pair.Key.Name, pair.Value.Value),
                    StringComparer.Ordinal);
            return Task.FromResult(result);
        }
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, LocalizedStringEntry>> GetAllStringsForCultureAsync(string culture, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        lock(_sync) {
            var result = new Dictionary<string, LocalizedStringEntry>(StringComparer.Ordinal);
            foreach(var pair in _entries.Where(pair => pair.Key.Culture == culture)) {
                result[pair.Key.Name] = new LocalizedStringEntry(
                    pair.Value.Id,
                    pair.Key.ResourceSet,
                    culture,
                    pair.Key.Name,
                    pair.Value.Value);
            }

            return Task.FromResult<IReadOnlyDictionary<string, LocalizedStringEntry>>(result);
        }
    }

    /// <inheritdoc/>
    public bool TryGetString(string resourceSet, string culture, string name, [NotNullWhen(true)] out LocalizedStringEntry? entry) {
        lock(_sync) {
            if(FindEntry(resourceSet, culture, name) is { } found) {
                entry = new LocalizedStringEntry(found.Id, resourceSet, culture, name, found.Value);
                return true;
            }
        }

        entry = null;
        return false;
    }

    /// <inheritdoc/>
    public Task ReloadAsync(CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<string>> GetSupportedCulturesAsync(CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        lock(_sync) {
            IReadOnlyList<string> cultures = [.. _entries.Keys
                .Select(static key => key.Culture)
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)];
            return Task.FromResult(cultures);
        }
    }

    /// <inheritdoc/>
    public Task<ResourceAdminResult> CreateEntryAsync(string resourceSet, string culture, string name, string value, ResourceAdminOptions? options = null, CancellationToken cancellationToken = default) {
        ResourceAdminValidation.ValidateResourceSet(resourceSet);
        ResourceAdminValidation.ValidateCulture(culture);
        ResourceAdminValidation.ValidateKey(name);
        ResourceAdminValidation.ValidateValue(value);
        var normalized = ResourceAdminValidation.NormalizeOptions(options);
        cancellationToken.ThrowIfCancellationRequested();

        lock(_sync) {
            if(_entries.ContainsKey(new EntryKey(resourceSet, culture, name))) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.CreateEntry,
                    ResourceAdminConflictKind.AlreadyExists,
                    resourceSet,
                    culture,
                    name,
                    "The key already exists."));
            }

            if(normalized.DryRun) {
                return Task.FromResult(DryRun(ResourceAdminOperation.CreateEntry, 1));
            }

            var entry = new Entry(Guid.NewGuid(), value);
            _entries[new EntryKey(resourceSet, culture, name)] = entry;
            RaiseAudit(ResourceAdminOperation.CreateEntry, resourceSet, culture, name, null, entry.Id, null, value, normalized.Actor);
            return Task.FromResult(Applied(ResourceAdminOperation.CreateEntry, 1));
        }
    }

    /// <inheritdoc/>
    public Task<ResourceAdminResult> UpdateEntryAsync(string resourceSet, string culture, string name, string value, ResourceAdminOptions? options = null, CancellationToken cancellationToken = default) {
        ResourceAdminValidation.ValidateResourceSet(resourceSet);
        ResourceAdminValidation.ValidateCulture(culture);
        ResourceAdminValidation.ValidateKey(name);
        ResourceAdminValidation.ValidateValue(value);
        var normalized = ResourceAdminValidation.NormalizeOptions(options);
        cancellationToken.ThrowIfCancellationRequested();

        lock(_sync) {
            var key = new EntryKey(resourceSet, culture, name);
            if(!_entries.TryGetValue(key, out var existing)) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.UpdateEntry,
                    ResourceAdminConflictKind.NotFound,
                    resourceSet,
                    culture,
                    name,
                    "The key does not exist."));
            }

            if(normalized.DryRun) {
                return Task.FromResult(DryRun(ResourceAdminOperation.UpdateEntry, 1));
            }

            _entries[key] = existing with { Value = value };
            RaiseAudit(ResourceAdminOperation.UpdateEntry, resourceSet, culture, name, null, existing.Id, existing.Value, value, normalized.Actor);
            return Task.FromResult(Applied(ResourceAdminOperation.UpdateEntry, 1));
        }
    }

    /// <inheritdoc/>
    public Task<ResourceAdminResult> DeleteEntryAsync(string resourceSet, string culture, string name, ResourceAdminOptions? options = null, CancellationToken cancellationToken = default) {
        ResourceAdminValidation.ValidateResourceSet(resourceSet);
        ResourceAdminValidation.ValidateCulture(culture);
        ResourceAdminValidation.ValidateKey(name);
        var normalized = ResourceAdminValidation.NormalizeOptions(options);
        cancellationToken.ThrowIfCancellationRequested();

        lock(_sync) {
            var key = new EntryKey(resourceSet, culture, name);
            if(!_entries.TryGetValue(key, out var existing)) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.DeleteEntry,
                    ResourceAdminConflictKind.NotFound,
                    resourceSet,
                    culture,
                    name,
                    "The key does not exist."));
            }

            if(normalized.DryRun) {
                return Task.FromResult(DryRun(ResourceAdminOperation.DeleteEntry, 1));
            }

            _entries.Remove(key);
            RemoveOrphanNotes(resourceSet);
            RaiseAudit(ResourceAdminOperation.DeleteEntry, resourceSet, culture, name, null, existing.Id, existing.Value, null, normalized.Actor);
            return Task.FromResult(Applied(ResourceAdminOperation.DeleteEntry, 1));
        }
    }

    /// <inheritdoc/>
    public Task<ResourceAdminResult> RenameKeyAsync(string resourceSet, string oldName, string newName, ResourceAdminOptions? options = null, CancellationToken cancellationToken = default) {
        ResourceAdminValidation.ValidateResourceSet(resourceSet);
        ResourceAdminValidation.ValidateKey(oldName);
        ResourceAdminValidation.ValidateKey(newName);
        var normalized = ResourceAdminValidation.NormalizeOptions(options);
        cancellationToken.ThrowIfCancellationRequested();

        lock(_sync) {
            var affected = _entries.Keys
                .Where(key => key.ResourceSet == resourceSet && (key.Name == oldName || key.Name == newName))
                .ToList();

            if(!affected.Exists(key => key.Name == oldName)) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.RenameKey,
                    ResourceAdminConflictKind.NotFound,
                    resourceSet,
                    null,
                    oldName,
                    "The source key does not exist."));
            }

            if(affected.Exists(key => key.Name == newName)) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.RenameKey,
                    ResourceAdminConflictKind.TargetExists,
                    resourceSet,
                    null,
                    newName,
                    "The target key already exists."));
            }

            var moved = affected.Where(key => key.Name == oldName).ToList();
            if(normalized.DryRun) {
                return Task.FromResult(DryRun(ResourceAdminOperation.RenameKey, moved.Count));
            }

            foreach(var key in moved) {
                var entry = _entries[key];
                _entries.Remove(key);
                _entries[new EntryKey(resourceSet, key.Culture, newName)] = entry;
                RaiseAudit(ResourceAdminOperation.RenameKey, resourceSet, key.Culture, oldName, newName, entry.Id, entry.Value, null, normalized.Actor);
            }

            if(_notes.Remove(new NoteKey(resourceSet, oldName), out var note)) {
                _notes[new NoteKey(resourceSet, newName)] = note;
            }

            return Task.FromResult(Applied(ResourceAdminOperation.RenameKey, moved.Count));
        }
    }

    /// <inheritdoc/>
    public Task<ResourceAdminResult> DeleteResourceSetAsync(string resourceSet, string culture, ResourceAdminOptions? options = null, CancellationToken cancellationToken = default) {
        ResourceAdminValidation.ValidateResourceSet(resourceSet);
        ResourceAdminValidation.ValidateCulture(culture);
        var normalized = ResourceAdminValidation.NormalizeOptions(options);
        cancellationToken.ThrowIfCancellationRequested();

        lock(_sync) {
            var doomed = _entries
                .Where(pair => pair.Key.ResourceSet == resourceSet && pair.Key.Culture == culture)
                .ToList();

            if(doomed.Count == 0) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.DeleteResourceSet,
                    ResourceAdminConflictKind.NotFound,
                    resourceSet,
                    culture,
                    null,
                    "The resource set does not exist for this culture."));
            }

            if(normalized.DryRun) {
                return Task.FromResult(DryRun(ResourceAdminOperation.DeleteResourceSet, doomed.Count));
            }

            foreach(var pair in doomed) {
                _entries.Remove(pair.Key);
                RaiseAudit(ResourceAdminOperation.DeleteResourceSet, resourceSet, culture, pair.Key.Name, null, pair.Value.Id, pair.Value.Value, null, normalized.Actor);
            }

            RemoveOrphanNotes(resourceSet);
            return Task.FromResult(Applied(ResourceAdminOperation.DeleteResourceSet, doomed.Count));
        }
    }

    /// <inheritdoc/>
    public Task<ResourceAdminResult> RenameResourceSetAsync(string oldResourceSet, string newResourceSet, ResourceAdminOptions? options = null, CancellationToken cancellationToken = default) {
        ResourceAdminValidation.ValidateResourceSet(oldResourceSet);
        ResourceAdminValidation.ValidateResourceSet(newResourceSet);
        var normalized = ResourceAdminValidation.NormalizeOptions(options);
        cancellationToken.ThrowIfCancellationRequested();

        lock(_sync) {
            var affected = _entries.Keys
                .Where(key => key.ResourceSet == oldResourceSet || key.ResourceSet == newResourceSet)
                .ToList();

            if(!affected.Exists(key => key.ResourceSet == oldResourceSet)) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.RenameResourceSet,
                    ResourceAdminConflictKind.NotFound,
                    oldResourceSet,
                    null,
                    null,
                    "The source resource set does not exist."));
            }

            if(affected.Exists(key => key.ResourceSet == newResourceSet)) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.RenameResourceSet,
                    ResourceAdminConflictKind.TargetExists,
                    newResourceSet,
                    null,
                    null,
                    "The target resource set already exists."));
            }

            var moved = affected.Where(key => key.ResourceSet == oldResourceSet).ToList();
            if(normalized.DryRun) {
                return Task.FromResult(DryRun(ResourceAdminOperation.RenameResourceSet, moved.Count));
            }

            foreach(var key in moved) {
                var entry = _entries[key];
                _entries.Remove(key);
                _entries[new EntryKey(newResourceSet, key.Culture, key.Name)] = entry;
                RaiseAudit(ResourceAdminOperation.RenameResourceSet, newResourceSet, key.Culture, key.Name, null, entry.Id, entry.Value, null, normalized.Actor);
            }

            foreach(var note in _notes.Keys.Where(note => note.ResourceSet == oldResourceSet).ToList()) {
                _notes[new NoteKey(newResourceSet, note.Name)] = _notes[note];
                _notes.Remove(note);
            }

            return Task.FromResult(Applied(ResourceAdminOperation.RenameResourceSet, moved.Count));
        }
    }

    /// <inheritdoc/>
    public Task<string?> GetNoteAsync(string resourceSet, string name, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        lock(_sync) {
            return Task.FromResult(_notes.TryGetValue(new NoteKey(resourceSet, name), out var note) ? note.Value : null);
        }
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, string>> GetNotesAsync(string resourceSet, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        lock(_sync) {
            IReadOnlyDictionary<string, string> notes = _notes
                .Where(pair => pair.Key.ResourceSet == resourceSet)
                .OrderBy(static pair => pair.Key.Name, StringComparer.Ordinal)
                .ToDictionary(static pair => pair.Key.Name, static pair => pair.Value.Value, StringComparer.Ordinal);
            return Task.FromResult(notes);
        }
    }

    /// <inheritdoc/>
    public Task<ResourceAdminResult> SetNoteAsync(string resourceSet, string name, string note, ResourceAdminOptions? options = null, CancellationToken cancellationToken = default) {
        ResourceAdminValidation.ValidateResourceSet(resourceSet);
        ResourceAdminValidation.ValidateKey(name);
        ResourceAdminValidation.ValidateNote(note);
        var normalized = ResourceAdminValidation.NormalizeOptions(options);
        cancellationToken.ThrowIfCancellationRequested();

        lock(_sync) {
            if(!_entries.Keys.Any(key => key.ResourceSet == resourceSet && key.Name == name)) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.SetNote,
                    ResourceAdminConflictKind.NotFound,
                    resourceSet,
                    null,
                    name,
                    "The key does not exist in any culture."));
            }

            if(normalized.DryRun) {
                return Task.FromResult(DryRun(ResourceAdminOperation.SetNote, 1));
            }

            var key = new NoteKey(resourceSet, name);
            var existing = _notes.TryGetValue(key, out var current) ? current : null;
            var persisted = existing is null ? new Note(Guid.NewGuid(), note) : existing with { Value = note };
            _notes[key] = persisted;
            RaiseAudit(ResourceAdminOperation.SetNote, resourceSet, string.Empty, name, null, persisted.Id, existing?.Value, note, normalized.Actor);
            return Task.FromResult(Applied(ResourceAdminOperation.SetNote, 1));
        }
    }

    /// <inheritdoc/>
    public Task<ResourceAdminResult> DeleteNoteAsync(string resourceSet, string name, ResourceAdminOptions? options = null, CancellationToken cancellationToken = default) {
        ResourceAdminValidation.ValidateResourceSet(resourceSet);
        ResourceAdminValidation.ValidateKey(name);
        var normalized = ResourceAdminValidation.NormalizeOptions(options);
        cancellationToken.ThrowIfCancellationRequested();

        lock(_sync) {
            var key = new NoteKey(resourceSet, name);
            if(!_notes.TryGetValue(key, out var existing)) {
                return Task.FromResult(Conflict(
                    ResourceAdminOperation.DeleteNote,
                    ResourceAdminConflictKind.NotFound,
                    resourceSet,
                    null,
                    name,
                    "The key has no note."));
            }

            if(normalized.DryRun) {
                return Task.FromResult(DryRun(ResourceAdminOperation.DeleteNote, 1));
            }

            _notes.Remove(key);
            RaiseAudit(ResourceAdminOperation.DeleteNote, resourceSet, string.Empty, name, null, existing.Id, existing.Value, null, normalized.Actor);
            return Task.FromResult(Applied(ResourceAdminOperation.DeleteNote, 1));
        }
    }

    private bool HasEntries(string resourceSet, string culture) =>
        _entries.Keys.Any(key => key.ResourceSet == resourceSet && key.Culture == culture);

    private Entry? FindEntry(string resourceSet, string culture, string name) =>
        _entries.TryGetValue(new EntryKey(resourceSet, culture, name), out var entry) ? entry : null;

    private void RemoveOrphanNotes(string resourceSet) {
        var orphans = _notes.Keys
            .Where(note => note.ResourceSet == resourceSet
                && !_entries.Keys.Any(key => key.ResourceSet == resourceSet && key.Name == note.Name))
            .ToList();

        foreach(var note in orphans) {
            _notes.Remove(note);
        }
    }

    private void RaiseAudit(
        ResourceAdminOperation operation,
        string resourceSet,
        string culture,
        string key,
        string? newKey,
        Guid entryId,
        string? oldValue,
        string? newValue,
        string actor) =>
        Audited?.Invoke(this, new ResourceAdminAuditEventArgs(
            new ResourceAdminAuditContext(DateTimeOffset.UtcNow, actor, operation),
            new ResourceAdminAuditRow(resourceSet, culture, key, newKey, entryId),
            oldValue,
            newValue));

    private static ResourceAdminResult Applied(ResourceAdminOperation operation, int affectedEntries) =>
        new(operation, true, false, affectedEntries, null);

    private static ResourceAdminResult DryRun(ResourceAdminOperation operation, int affectedEntries) =>
        new(operation, false, true, affectedEntries, null);

    private static ResourceAdminResult Conflict(
        ResourceAdminOperation operation,
        ResourceAdminConflictKind kind,
        string resourceSet,
        string? culture,
        string? key,
        string detail) =>
        new(operation, false, false, 0, new ResourceAdminConflict(kind, resourceSet, culture, key, detail));

    private readonly record struct EntryKey(string ResourceSet, string Culture, string Name);

    private readonly record struct NoteKey(string ResourceSet, string Name);

    private sealed record Entry(Guid Id, string Value);

    private sealed record Note(Guid Id, string Value);

    private sealed class DemoResourceSet(DemoResourceAdminStore store, string resourceSet, string culture) : ILocalizationResourceSet {
        public string ResourceSet { get; } = resourceSet;

        public string Culture { get; } = culture;

        public CultureInfo GetCultureInfo() => CultureInfo.GetCultureInfo(Culture);

        public Task<LocalizedStringEntry> GetStringAsync(string name, CancellationToken cancellationToken = default) =>
            store.GetStringAsync(ResourceSet, Culture, name, cancellationToken);

        public Task<IReadOnlyDictionary<string, LocalizedStringEntry>> GetAllStringsAsync(CancellationToken cancellationToken = default) =>
            store.GetAllStringsAsync(ResourceSet, Culture, cancellationToken);

        public bool TryGetString(string name, [NotNullWhen(true)] out LocalizedStringEntry? entry) =>
            store.TryGetString(ResourceSet, Culture, name, out entry);
    }
}
