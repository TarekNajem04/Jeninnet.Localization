# Release Notes

This page is the user-facing release record. `CHANGELOG.md` remains the development journal; this page
summarizes what a release contains and what a consumer can rely on.

## Current status

**Stable release: `1.0.0` (2026-11-28).** The 44 packages are versioned together; NuGet and GitHub
Releases are the canonical source for the published version and notes. `1.0.0` is the first stable
contract. Preview packages are superseded; pin `1.0.0` and review `CHANGELOG.md` before upgrading.

- [Latest GitHub release](https://github.com/TarekNajem04/Jeninnet.Localization/releases)
- [NuGet packages](https://www.nuget.org/packages/Jeninnet.Localization.Core)
- [Migration guide](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/MIGRATION.md)

## 1.0.0 — first stable release (2026-11-28)

`1.0.0` is the first stable contract and adds no new feature scope. It removes the six raw
`ILocalizationResourceSet` write members (`Add`/`Update`/`Delete`, single and enumerable overloads).
The resource-set contract is read-only; every write goes through `IResourceAdminStore`, with
validation, conflict reporting, audit, and history. The stable surface contains **zero** public
`[Obsolete]` members.

### What shipped

- **44 packages** at one version: 42 cross-platform packages plus the MAUI and WinUI host
  integrations, all built from the same code for `net10.0` (LTS) and `net11.0` (STS).
- The complete provider, interchange, translation, integration, analyzer, generator, and tooling
  surface described in the [package map](../appendix/02-package-map.md); no package was removed.
- One discoverability metapackage, `Jeninnet.Localization`, which references `Abstractions`, `Core`,
  and `Storage`; the one-provider rule still applies.

### Stable contract

- The 44 committed API baselines are the release gate. A public signature change is a reviewed
  event that requires a baseline update, a migration note, and a package-graph review.
- Patch releases are backward-compatible. A breaking public change requires a major-version
  decision under the [compatibility policy](07-compatibility-and-versions.md).
- The analyzer baseline is zero-message, the build treats warnings as errors, and the analyzer,
  style, and formatting gates run at info severity.

### Verification

- Both solutions build with **0 warnings / 0 errors**. Library tests: **2,123 passed / 6 skipped**
  on each TFM; host integrations: **3 passed / 1 skipped**.
- API baselines: **44/44** content-identical; the removed raw-CRUD members are the only intentional
  public break since preview.3.
- Package validation: **44 `.nupkg` and 42 `.snupkg`**; the consumers solution passes **11/11** per
  TFM from the packed feed, and console, ASP.NET Core, and platform smoke paths pass.
- Native AOT: `win-x64` published and ran on both TFMs; Linux AOT is the CI gate. SQLite is verified
  in the post-removal suite; SQL Server, MySQL, and PostgreSQL post-removal runs are marked
  unverified in this environment, while the preview.3 runs were green.
- Performance evidence was refreshed on 2026-11-28; no path regressed above the run's noise
  envelope. Security review: zero vulnerable or deprecated packages, zero open Dependabot, code
  scanning, secret scanning, or advisory alerts.
- Documentation: 1,043 relative links across 172 documents, Arabic-text and README-claims gates green,
  and DocFX builds with zero warnings. A runnable admin authorization sample proves the fail-closed
  401/403 boundary.
- Pre-publication servicing refresh: `Microsoft.WindowsAppSDK` moved from `1.8.260529003` to
  `1.8.260921001` in the same 1.8 line; the full CI matrix and the stable rehearsal were re-run on
  the final tree. The publication tree bootstraps the pinned workload set, generates the SPDX SBOM
  from the clean packed-package directory, and records preview packages as superseded by `1.0.0`.

### Upgrading from 1.0.0-preview.3

- **Only public break:** the six raw resource-set write members are gone. Replace seeding, tests,
  and administration code with `IResourceAdminStore` (or `ResourceSynchronizer` for bulk seeding).
  The replacement table is in the [migration guide](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/MIGRATION.md).
- **No other source change is required.** The preview.3 API surface is otherwise preserved; pin the
  `1.0.0` package version and rebuild.
- **Do not mix preview and stable packages** in one restore. Clear the package cache or use a fresh
  package folder after the upgrade.

### Support

`1.0.0` is the current supported stable line; previews are superseded. Security reports go through
GitHub Security Advisories. The supported TFMs, response targets, issue triage, and patch-release
process are recorded in [Versions and support](07-compatibility-and-versions.md) and
[`SECURITY.md`](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/.github/SECURITY.md).

## 1.0.0-preview.3 — hardening candidate

This release adds no new public API. It freezes the surface and removes release risk before `1.0.0`.

- **Surface freeze.** All 44 API baselines were content-identical to the preview.3 tree; the six
  deliberate raw-CRUD `[Obsolete]` members were present at that point. `1.0.0` removes them; see the
  section above. `api-compat` acknowledged only the rename recorded below.
- **Analyzer and quality gates.** 21 info-level IDE diagnostics were resolved, the tracked analyzer
  ledger is zero, and CI now enforces style plus analyzer diagnostics at info severity. The Sonar
  gate is green with 0% new duplication.
- **Dependency currency.** SonarAnalyzer 10.37, Windows SDK BuildTools 10.0.28000, the in-lane
  Npgsql 10.0.4 patch, and Avalonia 12.2.0. Five major upgrades are deferred with recorded exit
  criteria.
- **.NET 11 servicing.** SDK/runtime `11.0.100`/`11.0.0`, Roslyn `5.12` alignment, and Native AOT
  smoke green on both TFMs (`win-x64`, plus `linux-x64` in CI).
- **Evidence.** The compatibility page records the verified OS × TFM × AOT × host × database matrix,
  including real SQL Server 2025, MySQL 9, and PostgreSQL 17 runtime lookups.
- **Performance.** The 2026-11-23 refresh re-measured every documented hot path. A cache-hit
  regression introduced by the preview.3 deduplication refactor was found and fixed: memory-cached
  lookups measured 86–100 ns before the fix and 68–72 ns after it, back inside the preview.2 range.
  Conditions and results are recorded in [Performance evidence](../04-operations/07-performance-evidence.md).
- **Supply chain.** Every release attaches an SPDX 2.2 SBOM generated from the packed artifacts and a
  GitHub build-provenance attestation. Packages are not certificate-signed; the verification chain
  and the deferred signing decision are documented in
  [Security](../04-operations/02-security.md#release-artifact-verification).

### Upgrading from 1.0.0-preview.2

- **Breaking (preview scope):** `ProviderFeature` is now `ProviderFeatures`. Update type references;
  member names and values are unchanged.
- **Additive:** providers' options now derive from the shared abstract `TranslationProviderOptions`.
  Existing property usage is source-compatible; configuration binding continues to work.
- **Behavior:** no lookup, fallback, formatting, or provider-selection behavior changed. The full
  suite (2139 passed / 1 skipped per TFM with the database services running) is the evidence.
- **Packages:** pin `1.0.0-preview.3`; `1.0.0-preview.2` remains available as the previous preview.

## 1.0.0-preview.2 — ecosystem depth

- **44 packages**, adding the `Jeninnet.Localization` discoverability metapackage, the INI and TOML
  catalog providers, the DeepL machine-translation provider, the vendor-neutral TMS contract with
  Crowdin and Weblate connectors, the composite provider, and the message-provider caching
  decorators.
- **Runtime matrix:** `net10.0` (LTS) and `net11.0` (STS) from the same code; MAUI stays on
  `net10.0` and WinUI on `net10.0-windows10.0.19041.0`.
- **Quality:** 22.7% duplication debt accepted at the preview cut and cleared afterwards; Sonar
  quality gate green on the current main; analyzer ledger enforceable in CI.

## 1.0.0-preview.1 — first public release

The first release includes the complete library described by this book:

- **Core pipeline and contracts** — `Jeninnet.Localization.Abstractions`, `Core`, and `Storage`:
  exact-match providers, single-owner culture fallback, formatting, plural and ICU (International Components for Unicode) support, the
  store-backed `IStringLocalizer` bridge, and registration.
- **Message providers** — Memory, JSON, XML, ResX, Satellite, PO (Portable Object)/MO (Machine Object), Pseudo, SQL Server, PostgreSQL,
  MySQL, SQLite, and the EF Core resource-set store.
- **Translation providers** — Azure Translator v3 and Google Cloud Translation, with caching,
  batching, glossaries, translation memory, and resilience on the Azure side.
- **Framework integrations** — Avalonia, MAUI, and WinUI host culture, ASP.NET Core request localization, MVC validation and view
  localization, DataAnnotations, Blazor (circuit and static scope), JavaScript delivery, and
  diagnostics/health checks.
- **Interchange** — CSV, PO, ResX, and XLIFF (XML Localization Interchange File Format) catalog formats with shared keys, statuses, and
  translator notes.
- **Tooling** — the compile-time key generator, the `JLNLOC001` analyzer and code fix, and the
  `jeninnet-localization-keys` parity tool.
- **Samples and reference application** — the BookStore reference application across six hosts and
  the classic `ResourceManager`-style sample.

The complete package inventory, dependencies, and "which package do I need?" guidance are in the
[package map](../appendix/02-package-map.md).

## Installation

The published workflow is:

```powershell
dotnet add package Jeninnet.Localization.Core --version 1.0.0-preview.1
dotnet add package Jeninnet.Localization.Providers.Json --version 1.0.0-preview.1
```

For local development against the source tree, pack the solution into the local feed and add
`--source`:

```powershell
dotnet pack Jeninnet.Localization.slnx -c Release
dotnet add package Jeninnet.Localization.Core --source ..\artifacts
```

Package READMEs document the registration, options, and behavior for each package. The
[installation chapter](../01-getting-started/02-installation.md) covers project setup and the
first registration.

## Supported frameworks and versions

- Runtime libraries target `net10.0` (LTS) and `net11.0` (STS) from the same code with
  no TFM-conditional branches; C# language version is 15.0. (`1.0.0-preview.1`
  shipped `net8.0`, `net9.0`, and `net10.0`; the triple matrix was retired after both older
  runtimes reached end of support in November 2026.)
- Build-time Roslyn tooling targets `netstandard2.0` because it runs in the compiler.
- The parity tool targets `net10.0` and is packaged as a .NET tool.
- Host integrations keep their own single-TFM targets (MAUI `net10.0`,
  WinUI `net10.0-windows10.0.19041.0`); samples stay on `net10.0`.
- AOT (Ahead-of-Time) and trimming posture, including the EF Core exclusion and annotated reflection surfaces, is
  documented in [AOT and trimming](../aot-and-trimming.md) and
  [Versions and support](07-compatibility-and-versions.md).

## Verification posture

The release is gated by repository evidence, not by a version number:

- the full test suite, including architecture, contract, provider, integration, interchange, and
  analyzer tests;
- 44 committed public-API baselines, one per packable assembly;
- package validation and the consumer solution, which restores from the packed feed rather than
  project references;
- the Native AOT smoke consumer in CI;
- the reference application across API, MVC, Blazor Server, WinForms, WPF, and Blazor Hybrid.

The exact counts change as the suite grows; `CHANGELOG.md` and the test project are the source of
truth.

## Change policy

`1.0.0` is the first stable package set. The public surface is frozen: a patch release is
backward-compatible, and a breaking public change requires a major-version decision, a baseline
update, a migration note, and a package-graph review. Every intentional public change is recorded in
`CHANGELOG.md`; the committed API baselines enforce the contract described in
[Versions and support](07-compatibility-and-versions.md).

The preview history remains below. `1.0.0-preview.1` was the first published package set, so there
is no earlier Jeninnet package to upgrade from; preview packages are superseded by `1.0.0`.

## Known limitations

The boundaries an evaluator should read before adopting the library are consolidated in
[Known limitations](10-known-limitations.md). They are deliberate design choices, not a bug list.

## Related documentation

- [Installation and first registration](../01-getting-started/02-installation.md)
- [Versions and support](07-compatibility-and-versions.md)
- [Known limitations](10-known-limitations.md)
- [Package map](../appendix/02-package-map.md)
- [Deployment](../04-operations/01-deployment.md)
- [Migration guide](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/MIGRATION.md)
- [Repository changelog](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/CHANGELOG.md)
- [Repository README](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/README.md)

## License

MIT — see [`LICENSE`](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/LICENSE).
