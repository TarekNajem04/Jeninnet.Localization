# Compatibility and Versions

This chapter states the support posture the repository actually enforces. It is deliberately
conservative: `1.0.0` is the first stable contract, and the promises are the ones encoded in the
build, the API baselines, and the tests.

## Target frameworks and language

- **Runtime libraries:** `net10.0` (.NET 10 LTS, supported through November 2028) and
  `net11.0` (.NET 11 STS). Every cross-platform runtime library ships both `lib/net10.0` and
  `lib/net11.0` assets from the same code with no TFM-conditional branches. The build-time analyzer
  and generator target `netstandard2.0`; the parity tool targets `net10.0`.
- **Hosts and samples:** `net10.0` (desktop hosts use `net10.0-windows`; MAUI uses `net10.0`, WinUI uses `net10.0-windows10.0.19041.0`). Hosts follow their own lifecycles and stay on net10 for the `1.0.0` line.
- **Platform integrations:** MAUI targets `net10.0`; WinUI targets `net10.0-windows10.0.19041.0`; Avalonia follows the runtime libraries (`net10.0` and `net11.0`).
- **C# language version:** 15.0. The compiler is provided by the .NET 11 SDK, and the generated
  assemblies target the .NET 10 LTS and .NET 11 STS runtimes.
- **Nullable reference types:** enabled in every project.
- **Warnings:** treated as errors, with .NET analyzers, SonarAnalyzer, and code-style enforcement at
  build time.
- **Build-time Roslyn tooling:** the key generator, the localizability analyzer, and the code-fix
  assembly target `netstandard2.0` so they load in every Roslyn host. They never execute in the
  published application.
- **Parity tool:** `net10.0` single-TFM, packaged as a .NET tool with command name
  `jeninnet-localization-keys` (a net10 tool runs under newer SDKs via roll-forward).

The runtime libraries target .NET 10 and .NET 11. The compatibility boundary is enforced by
building, testing, packing, and restoring both targets; the same TFM-independent public API
baseline is checked for the cross-platform assemblies on each target, and the Windows host
suite covers the platform-specific baselines. There is no support claim for older .NET versions.

> Support windows: .NET 8 and .NET 9 reached end of support in November 2026.
> `1.0.0-preview.1` shipped the `net8.0`/`net9.0`/`net10.0` matrix; starting with the
> current tree, `net10.0` (LTS) and `net11.0` (STS) are built, tested, and shipped. Consumers on older
> runtimes stay on `1.0.0-preview.1`.

## Support matrix

| Area | `net10.0` | `net11.0` | Notes |
|---|---|---|---|
| Packable assemblies (42 cross-platform) | Built, tested, packed | Built, tested, packed | 39 runtime libraries plus the analyzer, generator, and tool; same code, no TFM branches; one TFM-independent API baseline |
| Library test suite | Green | Green | Same expectations on both runtimes, separate CI legs |
| Benchmarks project | Green | Builds; BDN cannot run it | BenchmarkDotNet 0.15.8 predates net11 (see performance evidence) |
| NativeAOT smoke | Published + run (win-x64, linux-x64) | Published + run (win-x64, linux-x64) | Per-TFM ILCompiler pins (`10.0.15` / `11.0.0`) |
| Consumer validation | Restore, build, test, run | Restore, build, test, run | From the packed feed, per-TFM output dirs |
| MAUI / WinUI integrations | `net10.0` / `net10.0-windows10.0.19041.0` | Not targeted | Host lifecycles (MAUI 10 packages, WinAppSDK 1.8); stay net10 for the `1.0.0` line |
| Samples | `net10.0` | Not targeted | Follow the host selectors, not the library matrix |

### Verified matrix (2026-11-28)

The following combinations were exercised for the post-removal `1.0.0` tree. "Verified" means a
build plus the applicable run/test evidence; it is not a forward-looking promise.

| Operating system | Core build + tests (`net10.0` / `net11.0`) | Host suites | Native AOT smoke |
|---|---|---|---|
| Windows | **Verified post-removal**: main and Windows solutions 0/0; library tests green on both TFMs; consumer and sample tests green | WinUI, WPF, WinForms, MAUI, Avalonia, Blazor, MVC, API: build verified; desktop/platform host tests green | `win-x64` verified on both TFMs (`SMOKE OK`, exit 0) |
| Linux | CI verified on `ubuntu-latest` for preview.3; the post-removal re-run is part of the publication CI because the release branch is not pushed before publication | Not applicable (host suites are Windows-only) | `linux-x64` verified on both TFMs in the preview.3 CI run; post-removal re-run in the publication CI |
| macOS | CI verified on `macos-latest` for preview.3; post-removal re-run in the publication CI | Not applicable | Not verified |

Database engines (real-server runtime lookups, both TFMs):

| Engine | Verified version | Result |
|---|---|---|
| SQL Server | 2025 (container, preview.3) | **Unverified in this environment for the post-removal tree**: no local server and no Docker daemon. The preview.3 run was green. |
| MySQL | 9 (container, preview.3) | **Unverified in this environment for the post-removal tree**: no local server and no Docker daemon. The preview.3 run was green. |
| PostgreSQL | 17 (container, preview.3) | **Unverified in this environment for the post-removal tree**: no local server and no Docker daemon. The preview.3 run was green. |
| SQLite | in-memory / file | **Verified** in the post-removal default test run; EF Core store and provider suites green. |

The database runtime tests are opt-in: they read `JENINNET_TEST_SQLSERVER_CONNECTION`,
`JENINNET_TEST_MYSQL_CONNECTION`, and `JENINNET_TEST_POSTGRESQL_CONNECTION`, and report
inconclusive when the variable is unset so a CI run without servers stays green. The `1.0.0`
matrix therefore records the server engines as unverified in this environment rather than inferring
coverage; the opt-in tests remain ready for the publication environment.

## Versioning

- There is one solution-wide version, declared once in `Directory.Build.props`. The `1.0.0` release
  uses that single declaration; all packages are packed from the same commit.
- Project name, assembly name, root namespace, and package id are unified. Projects must not declare
  their own `<Version>`.
- `1.0.0-preview.1` is the first public release (35 packages). `1.0.0-preview.2` introduced the
  44-package set: the discoverability metapackage, the INI and TOML providers, the DeepL provider,
  the TMS connector contract with its Crowdin and Weblate implementations, the composite provider,
  and the message-provider caching decorators. `1.0.0-preview.3` ships the same 44 packages with
  refreshed dependencies and the hardening work recorded in `CHANGELOG.md`.
- `CHANGELOG.md` is the release-notes source. It records intentional public changes; after
  `1.0.0`, the public surface is frozen and patch releases are backward-compatible.
- `1.0.0` removes the six raw `ILocalizationResourceSet` write members (`Add`/`Update`/`Delete`,
  single and enumerable overloads). The resource-set contract is read-only; every write goes through
  `IResourceAdminStore`. The stable surface contains **zero** public `[Obsolete]` members, and the
  architecture test fails on any new one.

The committed API baselines are the compatibility gate. A change that alters a public signature is a
deliberate, reviewed event, not an accident that slips into a build.

## API baselines

Every packable assembly has a committed baseline under
`tests/Jeninnet.Localization.Tests/ApiBaselines/*.Api.txt`. The test
`PublicApiSurface_MatchesCommittedBaselines` loads each assembly, dumps its exported surface, and
compares it line by line. An accidental public addition, removal, or signature change fails with a
diff.

- The inventory is 44 packable assemblies. The 42 cross-platform assemblies share one baseline under each supported runtime target; MAUI targets `net10.0` and WinUI targets `net10.0-windows10.0.19041.0`, and both are validated by the Windows host suite.
- Regeneration is explicit: set `JENINNET_API_REGEN=1` and run the regeneration test. Without the
  variable, the test is inconclusive, so a normal test run cannot silently rewrite the baselines.
- Baselines are per assembly, deterministic, and offline. No third-party API-comparison tool is used.
- Package validation runs in CI with `EnablePackageValidation=true`, and the consumer solution
  validates the packed packages from the local feed.

The practical rule for contributors: if the baseline test fails, decide whether the API change is
intended. If it is, regenerate the baseline in the same change and explain why. If it is not, fix the
code. Do not regenerate to make a red build green.

## Breaking-change process

The repository records architecture decisions (ADs) before implementation. The process summary, without
private links:

1. **Proposal.** A change that affects a public contract, dependency direction, or package identity
   starts as a design proposal and is recorded as an architecture decision.
2. **Review.** The decision records the contract, the alternatives, and the consequences. This is
   where "should this be a new API or a rename?" is settled.
3. **Implementation.** The change lands with tests and updated documentation.
4. **Baseline update.** The affected `.Api.txt` files are regenerated deliberately.
5. **Changelog.** An intentional public change is listed under `### Changed` with a migration note
   where one is needed.
6. **Package validation.** The packed packages and the consumer solution must still validate.

With `1.0.0` stable, changes to the public surface follow the mechanism above. Patch releases are
backward-compatible; a change that alters a public signature requires a major-version decision, a
baseline update, a migration note, and a review of the package dependency graph. The changelog
contains the preview-era example: the XLIFF (XML Localization Interchange File Format) status type
was renamed to the shared `CatalogKeyStatus` across the interchange family.

## Support and patch policy

`1.0.0` is the current stable line. The latest stable minor receives fixes; preview packages are
superseded when `1.0.0` publishes. Supported TFMs are `net10.0` and `net11.0` as listed above. The
repository has not published a release cadence or a long-term support window, so no such promise is
claimed.

| Stage | Target |
|---|---|
| Acknowledge a private security report or a new issue | 2 business days |
| Triage severity and affected versions | 5 business days |
| Critical or high fix / documented mitigation | 7 days |
| Moderate fix | 30 days |
| Low finding | Next scheduled release |

A patch release stays on the latest stable minor (`1.0.x`), updates `CHANGELOG.md`, and reruns the
build, test, package-validation, consumer, and documentation gates before publishing through the
same provenance workflow. A breaking public change is never a patch. Security reports follow
[`SECURITY.md`](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/.github/SECURITY.md);
day-to-day support and issue triage follow
[`SUPPORT.md`](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/.github/SUPPORT.md).

## AOT and trimming

Every packable runtime library that targets a supported runtime TFM (`net10.0` and `net11.0`) builds with `IsAotCompatible=true` unless it is
explicitly excluded. That enables the trim/AOT (Ahead-of-Time) analyzers and stamps trimmable metadata; warnings are
errors.

The exclusions are documented in [AOT and trimming](../aot-and-trimming.md):

- **EF Core (Entity Framework Core) store** — `IsAotCompatible=false` because EF Core is not fully trim- or AOT-safe.
- **Generator and analyzer assemblies** — `netstandard2.0` build-time tooling; the runtime contract
  does not apply.
- **Annotated reflection surfaces** — validation attributes that resolve members by reflection and
  `LocalizedResourceDiscovery` are annotated with `RequiresUnreferencedCode` /
  `DynamicallyAccessedMembers`. The annotations are honest propagation of BCL (Base Class Library) behavior.
- **Source-generated JSON** is used everywhere a serializer is used; the JavaScript endpoint maps a
  `RequestDelegate`; missing-key call-site capture uses `DiagnosticMethodInfo.Create`.

Plural rules are table-driven and compile no rules at runtime, so pluralization participates in AOT
without exclusions. The Native AOT smoke consumer publishes and runs localize/format/cache/translate
paths per TFM in CI (`net10.0` and `net11.0`).

## Package dependency rules

The dependency graph is intentionally shallow:

| Layer | May reference | Must not reference |
|---|---|---|
| `Abstractions` | BCL | Core, providers, integrations, storage implementations |
| `Core` | `Abstractions` | Providers, integrations, EF Core |
| `Storage` | BCL | Core, providers |
| Provider implementations | `Abstractions`; `Storage` for file models; `Database.Abstractions` for DB vendors | Core |
| EF Core store | `Abstractions`, EF Core, configuration abstractions | Core |
| Interchange packages | `Interchange.Abstractions` | Provider or Core runtime types |
| Translation providers | `Abstractions`, HTTP/Options infrastructure | Core |
| Avalonia integration | `Abstractions`, Avalonia, `Microsoft.Extensions.DependencyInjection.Abstractions` | Core |
| MAUI integration | `Abstractions`, `Microsoft.Maui.Core`, `Microsoft.Maui.Essentials`, `Microsoft.Extensions.DependencyInjection.Abstractions` | Core |
| WinUI integration | `Abstractions`, `Microsoft.WindowsAppSDK`, `Microsoft.Extensions.DependencyInjection.Abstractions` | Core |
| MVC validation integration | `Core` (the single documented `Integration → Core` edge), ASP.NET Core shared framework | Other integrations |
| Blazor, JavaScript, Diagnostics, RequestLocalization | `Abstractions`, ASP.NET Core or hosting framework references where required | Core |
| DataAnnotations integration | BCL, DataAnnotations, `Microsoft.Extensions.Localization.Abstractions` | Core, Abstractions |
| Tooling | BCL, Roslyn | Runtime libraries (the parity tool is standalone) |

The table lists library-to-library edges; approved BCL and `Microsoft.Extensions.*` packages are
additional edges documented by each project.

The **exactly-one provider** rule is a runtime rule, not a package-reference rule. A host may
reference several provider packages, but it must register exactly one. The selector resolves the
instances and throws when more than one is present.

```csharp
services.AddLocalization();
services.AddJsonLocalization(options => options.FilePath = "Localization/en.json");
// Do not add a second provider registration.
```

Integrations that need ASP.NET Core types declare a `FrameworkReference` on
`Microsoft.AspNetCore.App`. The Diagnostics integration depends only on
`Microsoft.Extensions.Diagnostics.HealthChecks` and Abstractions, so it works in any
`Microsoft.Extensions.Hosting` host.

There is no OpenTelemetry package dependency. Observability uses BCL `ActivitySource` and `Meter`
names; consumers wire the SDK side themselves.

## Compatibility checklist for a change

- Does the change alter a public signature? If yes, update the baseline deliberately.
- Does it change a provider's options, defaults, or validation? Update the provider reference and
  tests; options are construction snapshots.
- Does it change a diagnostic ID, activity name, metric name, or tag? Treat it as breaking for
  dashboards and suppressions.
- Does it add a project reference that violates the table above? The architecture tests will fail.
- Does it add a package that is not trim-safe? Annotate it honestly or exclude the project from the
  AOT contract.
- Does it change the catalog format or interchange shape? Bump the report schema or record the
  migration; byte-identical round trips are a test invariant.
- Does it add a new provider package? Add it to the package inventory, the API baselines, and the
  provider reference.

## Worked example: a deliberate API change

Renaming a public method is a breaking change. Update the call sites and tests, run the solution tests
to see the baseline diff, regenerate the affected `.Api.txt` files with `JENINNET_API_REGEN=1`, and
review the diff as part of the change. Add a **Breaking:** changelog entry with a migration note, then
run package validation and the consumer solution. The baseline test is the gate that keeps the rename
from being accidental.

## Pitfalls

**Pitfall:** adding a per-project `<Version>`. The solution-wide version is centralized; the
architecture test rejects the override.

**Pitfall:** adding a new dependency edge without updating the architecture model. The graph test
fails, and the package inventory becomes misleading.

**Pitfall:** assuming the EF store is AOT-safe. It is explicitly excluded; use a non-EF provider for
trimmed or Native AOT deployments.

## Where to go next

- [Release notes](09-release-notes.md) for the current publication status and planned 1.0 scope.
- [Known limitations](10-known-limitations.md) for the support boundaries behind these promises.
- [AOT and trimming](../aot-and-trimming.md) for the enforced contract and smoke consumer.
- [Package map](../appendix/02-package-map.md) for the complete package inventory.
- [Tooling reference](05-tooling-reference.md) for the build-time package behavior.
- [Migration from Microsoft.Extensions.Localization](08-migration-from-ms-extensions.md) for a
  compatibility-driven migration.
