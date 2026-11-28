# Adoption Boundaries

This page is for the decision before installation: what Jeninnet.Localization provides, what it
deliberately leaves to the host, and which shapes it supports. It describes the library on its own
terms; it is not a feature comparison.

## The runtime in one page

- **One provider per composition.** A key resolves through exactly one registered message provider.
  Zero providers is valid and makes lookups return `null`; more than one fails when the provider
  selector is constructed. See [The mental model](04-mental-model.md).
- **Providers are exact-match.** A provider resolves one key for one culture. Parent-culture and
  default-culture fallback belong to `DefaultMessageLocalizer`, not to providers.
- **Formatting is explicit.** The default formatter handles named placeholders; the opt-in ICU
  formatter adds plural, select, number, and date patterns. See
  [Core API](../03-reference/01-core-api.md).
- **Culture selection is host code.** Request localization, `CurrentUICulture`, cookies, and layout
  direction are application responsibilities, except where a named integration explicitly owns
  them. See [Cultures and fallback](../02-guides/03-cultures-and-fallback.md).

## The store in one page

- **The store is separate from the message pipeline.** `ILocalizationStore` and its resource-set
  model do not replace the message provider; registering a store alone does not make
  `IMessageLocalizer` serve messages. See [Storage API](../03-reference/02-storage-api.md).
- **Writes are governed.** `ILocalizationResourceSet` is read-only in `1.0.0`; every write goes
  through `IResourceAdminStore`, with validation, conflict reporting, audit, and history.
- **Bulk movement is explicit.** `ResourceSynchronizer` supports dry-run, add, and opt-in update; it
  never deletes. See [Resource sets and the store](../02-guides/06-resource-sets-and-store.md).

## Supported host and deployment shapes

- **Runtime libraries:** `net10.0` (LTS) and `net11.0` (STS) from the same code.
- **Hosts:** ASP.NET Core, MVC, Blazor Server, Blazor Hybrid, WinForms, WPF, Avalonia, MAUI, and
  WinUI integrations ship with the repository. MAUI stays on `net10.0` and WinUI on
  `net10.0-windows10.0.19041.0`.
- **Providers:** in-memory, JSON, INI, TOML, XML, ResX, satellite assemblies, PO/MO, pseudo,
  SQLite, SQL Server, MySQL, PostgreSQL, the EF Core resource-set store, caching/composite
  decorators, machine translation, and TMS connectors.
- **Deployment:** file catalogs, compiled resources, relational databases, and Native AOT for the
  exercised non-EF paths. See [Compatibility and versions](../03-reference/07-compatibility-and-versions.md)
  and [AOT and trimming](../aot-and-trimming.md).

## Non-goals

1. **No web administration UI, review portal, or translation-management system.** The library
   provides APIs and tooling, not an editor, translator discussion, billing, or terminology
   management product. See [Known limitations](../03-reference/10-known-limitations.md).
2. **No provider merging, priority chain, or provider-level fallback.** Exactly one provider is
   resolved; composition is a separate, explicit decorator. See [The mental model](04-mental-model.md).
3. **No host authentication or authorization.** `IResourceAdminStore` is a capability contract; the
   host authenticates callers, authorizes admin methods, and supplies the audit actor. See
   [Security](../04-operations/02-security.md).
4. **No automatic culture middleware outside the named integrations.** The library supplies strings
   and fallback; request culture, cookie persistence, and layout direction remain host decisions.
5. **No release cadence or long-term support window.** The latest stable minor receives fixes; the
   repository does not promise an LTS timeline. See
   [Compatibility and versions](../03-reference/07-compatibility-and-versions.md).

## When the library fits

- The application wants key-driven messages with one deterministic provider and an explicit fallback
  order.
- The team needs file, compiled-resource, or relational providers behind the same contracts.
- Catalog administration needs validation, conflict reporting, audit, history, and a dry-run path.
- The host can own authentication, authorization, culture selection, and deployment.

## When it does not fit

- The application needs an out-of-the-box administration UI or a full translation-management
  workflow.
- The design requires several providers to merge, rank, or fall through in a provider-level chain.
- The host cannot provide authorization for administrative operations or cannot deploy catalogs and
  database schema.
- The team needs a guaranteed LTS window or a published release cadence.

## Verify before adopting

Read [Known limitations](../03-reference/10-known-limitations.md) for the design boundaries, the
[compatibility page](../03-reference/07-compatibility-and-versions.md) for the support matrix, and
the [migration guide](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/MIGRATION.md)
when replacing an existing localization layer. The [architecture summary](../03-reference/00-architecture.md)
explains the dependency rules behind the package layout.
