# Performance Evidence

This page is a reproducible evidence snapshot for the documented hot paths. It is not a benchmark
suite, a capacity promise, or an SLO. The repository's performance tests assert only that
measurements are positive and finite; the numbers below are harness medians (min/median/max across
blocks) and BenchmarkDotNet means from two consecutive runs on one machine, published so a reader
can see the shape of the costs and reproduce them.

For the structural explanation of the pipeline and provider costs, read
[Performance](03-performance.md) first. This page adds measurements, not new behavior.

## Environment and method

| Item | Value |
|---|---|
| Run date | 2026-11-28 (runs A and B on each runtime, back to back) |
| CPU | Intel Core i7-8850H @ 2.60 GHz |
| Runtime | net10 legs: .NET 10.0.15; net11 legs: .NET 11.0.0 (SDK 11.0.100) |
| OS | Microsoft Windows 10.0.26300 |
| Process / OS architecture | X64 / X64 |
| Logical processors | 12 |
| Server GC | Off |
| Stopwatch resolution | High-resolution, 10,000,000 Hz |
| Culture during the run | `en-NL` (formatting), `en-US` (UI) |
| Configuration | Release, no build |
| Test filter | `TestCategory=Performance` |
| Blocks / samples | 7 timed blocks for steady state; 5 for first-load, SQLite, and diagnostics |

The harness warms up each scenario, records elapsed time with `Stopwatch.GetTimestamp()`, and records
allocations with `GC.GetAllocatedBytesForCurrentThread()`. Each result reports min, median, and max
across blocks; the tables below use the median. Allocation is the median bytes per operation.

Reproduce from the repository root (run each runtime separately; compare medians
within one runtime, not across machines or busy runs):

```powershell
dotnet build tests/Jeninnet.Localization.Tests/Jeninnet.Localization.Tests.csproj -c Release
foreach ($tfm in @('net10.0', 'net11.0')) {
    dotnet test tests/Jeninnet.Localization.Tests/Jeninnet.Localization.Tests.csproj `
        -c Release --no-build -f $tfm `
        --filter "TestCategory=Performance" `
        --logger "console;verbosity=detailed"
}
```

The `RESULT`, `ENV`, and `NOTE` lines are written through the test context. Run the command twice and
compare medians; do not compare against another machine or a run made while the machine was busy.

## Core, store, database, and diagnostics

| Scenario | net10 Run A | net10 Run B | net11 Run A | net11 Run B | Alloc net10 (A / B) | Alloc net11 (A / B) |
|---|---:|---:|---:|---:|---:|---:|
| Memory provider, direct exact lookup, 1,000 keys | 62.1 ns | 74.7 ns | 72.1 ns | 71.3 ns | 0 / 0 B | 0 / 0 B |
| `IMessageLocalizer`, exact present, 1,000 keys | 550.8 ns | 707.3 ns | 613.8 ns | 613.6 ns | 88 / 88 B | 80 / 80 B |
| `IMessageLocalizer`, missing key, 1,000 keys | 255.3 ns | 405.2 ns | 925.5 ns | 605.3 ns | 208 / 208 B | 208 / 208 B |
| `IMessageLocalizer`, `fr-FR` fallback to `en`, 1,000 keys | 152.8 ns | 212.6 ns | 212.4 ns | 335.4 ns | 88 / 88 B | 80 / 80 B |
| ResX provider, repeated exact lookup | 132.5 ns | 156.0 ns | 178.8 ns | 170.4 ns | 0 / 0 B | 0 / 0 B |
| Store bridge, `IStringLocalizerFactory.Create` | 50.7 ns | 58.5 ns | 57.3 ns | 59.2 ns | 40 / 40 B | 40 / 40 B |
| Store bridge, `IStringLocalizer` indexer lookup | 218.6 ns | 315.2 ns | 305.5 ns | 274.7 ns | 144 / 144 B | 144 / 144 B |
| SQLite provider, in-memory DB, per-call connection + query | 93.2 µs | 116.6 µs | 124.0 µs | 122.6 µs | 2,576 / 2,576 B | 2,512 / 2,512 B |
| Diagnostics absent, no listeners | 150.0 ns | 182.7 ns | 212.8 ns | 185.2 ns | 88 / 88 B | 80 / 80 B |
| Diagnostics observed, activity + meter listeners recording | 6.82 µs | 9.27 µs | 10.37 µs | 6.20 µs | 1,849 / 1,849 B | 1,841 / 1,841 B |

The diagnostics run used 5,000 operations per block, 5 blocks, and 1,000 keys. The observed run
recorded 51,000 activities and 76,500 measurements in each pass. On .NET 10 the observed/absent
median ratio was 45.44 in run A and 50.75 in run B; on .NET 11 it was 48.74 in run A and
33.45 in run B. Listeners pay the recording cost; a host with no listeners pays only the
listener-guard checks, and the wide spread shows how much the listener cost depends on the run.

## File providers

First-load measures provider construction, file parse/load, and one exact lookup. Steady state
measures repeated exact lookups after the table is loaded. JSON and XML use the same key/template
fixtures.

| Scenario | net10 Run A | net10 Run B | net11 Run A | net11 Run B | Alloc net10 (A / B) | Alloc net11 (A / B) |
|---|---:|---:|---:|---:|---:|---:|
| JSON first load, 10 keys | 117.5 µs | 146.0 µs | 155.9 µs | 226.2 µs | 4,528 / 4,528 B | 4,504 / 4,504 B |
| XML first load, 10 keys | 165.0 µs | 188.5 µs | 196.9 µs | 178.9 µs | 12,744 / 12,744 B | 12,560 / 12,560 B |
| JSON first load, 1,000 keys | 736.7 µs | 803.6 µs | 647.5 µs | 793.4 µs | 334,040 / 334,040 B | 334,016 / 334,016 B |
| XML first load, 1,000 keys | 1.408 ms | 1.742 ms | 2.031 ms | 2.145 ms | 562,856 / 562,856 B | 562,664 / 562,664 B |
| JSON first load, 10,000 keys | 6.263 ms | 8.323 ms | 9.846 ms | 10.898 ms | 3,327,688 / 3,327,688 B | 3,327,888 / 3,327,888 B |
| XML first load, 10,000 keys | 23.732 ms | 28.999 ms | 28.958 ms | 28.592 ms | 5,458,584 / 5,458,584 B | 5,458,392 / 5,458,392 B |
| JSON steady state, 1,000 keys | 59.2 ns | 74.5 ns | 75.4 ns | 76.5 ns | 0 / 0 B | 0 / 0 B |
| XML steady state, 1,000 keys | 62.8 ns | 69.2 ns | 73.4 ns | 82.8 ns | 0 / 0 B | 0 / 0 B |
| JSON steady state, 10,000 keys | 51.5 ns | 62.1 ns | 62.5 ns | 68.8 ns | 0 / 0 B | 0 / 0 B |
| XML steady state, 10,000 keys | 51.6 ns | 64.1 ns | 63.6 ns | 72.5 ns | 0 / 0 B | 0 / 0 B |

The steady-state medians are dictionary lookups and do not touch the filesystem. The first load scales
with file size; XML parses more slowly and allocates more than JSON for the same fixture. A failed load
is not cached, so a broken file pays the failure cost again on the next attempt.

## Wave-2 micro-benchmarks (INI/TOML, caching, DeepL batching)

BenchmarkDotNet micro-benchmarks for the Wave-2 providers and the W2-01 caching layer:
`FileProviderBenchmarks` (INI/TOML steady-state hit and miss over a 100-key catalog),
`CacheDecoratorBenchmarks` (direct inner lookup versus memory-cached versus
distributed-cached steady-state hits), and `TranslationBatchBenchmarks` (DeepL
provider-side batching for 1, 10, and 50 keys over a fake transport with caching
disabled, so every invocation exercises the batch path). Like the rest of this page,
these are evidence, not SLOs: short-run jobs on one machine, reported as means.

### Environment and method

| Item | Value |
|---|---|
| Run dates | 2026-11-28 (two passes, net10), compared with the 2026-11-23 two-pass baseline |
| Runtime | .NET 10.0.15, X64 RyuJIT x86-64-v3, Concurrent Workstation GC |
| SDK | 11.0.100 |
| OS | Microsoft Windows 10.0.26300 |
| CPU | Intel Core i7-8850H @ 2.60 GHz |
| Configuration | Release, `ShortRun` job (1 launch, 3 warmup + 3 target iterations per benchmark) |
| Tool | BenchmarkDotNet v0.15.8, memory diagnoser on |

Reproduce from the repository root (about 2–4 minutes per class on the machine above; the
unfiltered run covers all five classes and takes roughly 20 minutes. Pass `-f net10.0` explicitly
now that the project multi-targets):

```powershell
dotnet run --project benchmarks/Jeninnet.Localization.Benchmarks -c Release -f net10.0 -- --filter "*"
```

Use `--filter "*FileProvider*"` (or `*CacheDecorator*`, `*TranslationBatch*`) to run one class.
The net11 leg is intentionally absent: BenchmarkDotNet v0.15.8 predates .NET 11 and
rejects the net11 runtime (`GetRuntimeVersion ... NotRecognized`), and only preview
BDN builds know it. The net11 runtime shape is covered by the in-repo measurement
harness above instead; BDN coverage on net11 waits for a stable BDN release.

The file fixtures are written to a per-process temp directory in `GlobalSetup` and warmed
before measurement; steady-state benchmarks never touch the filesystem. The DeepL fake
transport parses the request `text` array and answers with one index-aligned translation
per element: no network, no key, no delay. The distributed-cache stub is in-memory and
does not enforce TTL.

### Numbers

INI/TOML steady state, 100-key catalog, warmed (mean per operation; allocated bytes per
operation):

| Scenario | 2026-11-28 pass A | 2026-11-28 pass B | Allocated (A / B) | 2026-11-23 pass A | 2026-11-23 pass B |
|---|---:|---:|---:|---:|---:|
| INI hit | 21.72 ns | 17.07 ns | 0 / 0 B | 26.59 ns | 22.66 ns |
| INI miss | 18.73 ns | 15.05 ns | 0 / 0 B | 20.93 ns | 17.60 ns |
| TOML hit | 24.67 ns | 18.69 ns | 0 / 0 B | 24.32 ns | 23.34 ns |
| TOML miss | 18.17 ns | 15.02 ns | 0 / 0 B | 18.74 ns | 17.33 ns |

Decorator overhead, steady-state hits over the same warmed key (ratio against the direct
lookup in the same run):

| Scenario | 2026-11-28 pass A (ratio) | 2026-11-28 pass B (ratio) | Allocated (A / B) | 2026-11-23 pass A (ratio) | 2026-11-23 pass B (ratio) |
|---|---:|---:|---:|---:|---:|
| Direct inner hit | 19.58 ns (1.00) | 24.44 ns (1.01) | 0 / 0 B | 19.84 ns (1.00) | 20.68 ns (1.00) |
| Memory-cached hit | 71.39 ns (3.65) | 73.00 ns (3.01) | 0 / 0 B | 68.15 ns (3.44) | 72.38 ns (3.50) |
| Distributed-cached hit (in-memory stub) | 781.01 ns (39.90) | 652.57 ns (26.94) | 648 / 648 B | 795.60 ns (40.18) | 769.22 ns (37.21) |

DeepL provider-side batching, fake transport, caching disabled (mean per batch; the 50-key
batch is one full 50-text chunk):

| Scenario | 2026-11-28 pass A | 2026-11-28 pass B | Allocated (A / B) | 2026-11-23 pass A | 2026-11-23 pass B |
|---|---:|---:|---:|---:|---:|
| Batch, 1 key | 8.494 µs | 8.191 µs | 7.72 / 7.72 KB | 8.358 µs | 8.774 µs |
| Batch, 10 keys | 21.183 µs | 23.590 µs | 20.02 / 20.02 KB | 20.005 µs | 20.364 µs |
| Batch, 50 keys | 66.345 µs | 66.493 µs | 75.59 / 75.59 KB | 62.226 µs | 65.985 µs |

The 2026-11-23 passes found and fixed a cache-hit regression in the post-preview.2 deduplication
refactor: `CoalescingCacheEngine` now probes the memory store synchronously. The 2026-11-28 passes
measure the decorator at 71.39 and 73.00 ns (ratios 3.65 and 3.01), inside the post-fix range; no new
regression is present.

What the numbers show:

- **INI/TOML steady state matches the memory/JSON shape.** Hits and misses sit in the
  tens of nanoseconds with zero allocation, like the loaded JSON/XML lookups above: the
  file parse is a cold-path cost, the hot path is a dictionary lookup.
- **The memory decorator costs a few dictionary probes.** A warmed hit runs ~3.0–3.7× the
  direct lookup in the 2026-11-28 passes and allocates nothing.
- **The distributed decorator pays serialization plus a store round trip.** A warmed hit
  over the in-memory stub runs ~27–40× the direct lookup and allocates 648 B per call
  (the `0x01 + UTF-8` payload plus store bookkeeping). A real network store adds its own
  latency on top; the stub measures the decorator, not Redis.
- **Batching scales sub-linearly in provider-side work.** Ten keys cost well under 10×
  one key and fifty keys (one chunk) well under 50×: one HTTP exchange carries the whole
  chunk. The absolute microseconds are the fake-transport floor (JSON parse plus provider
  machinery), not service latency.

Caveats: one machine, short-run jobs (wide confidence intervals on nanosecond rows; the
2026-11-28 passes moved several file-provider means by ~2–6 ns against the 2026-11-23
runs), two passes per date, and stubbed transports. Compare scenarios within a run, not
against another machine.

## Formatter and localizer lookup micro-benchmarks

The same BenchmarkDotNet job and net10 host cover the remaining hot-path classes:
`FormatterBenchmarks` (named and positional placeholders plus ICU plural/select) and
`LocalizerLookupBenchmarks` (memory-provider hit, miss, and plural lookup through the
localizer). The 2026-11-28 passes are within the 2026-11-23 spread; the localizer hit and plural
paths are modestly faster, the miss path is unchanged within noise, and formatter costs are
unchanged.

| Formatter scenario | 2026-11-28 pass A | 2026-11-28 pass B | Allocated | 2026-11-23 pass A | 2026-11-23 pass B |
|---|---:|---:|---:|---:|---:|
| Named placeholder | 748.8 ns | 697.7 ns | 1,000 B | 746.2 ns | 700.6 ns |
| Positional placeholder | 722.3 ns | 771.8 ns | 1,056 B | 721.3 ns | 759.3 ns |
| ICU plural | 932.7 ns | 955.5 ns | 1,488 B | 928.9 ns | 943.0 ns |
| ICU select | 642.1 ns | 648.5 ns | 1,232 B | 656.0 ns | 631.0 ns |

| Localizer lookup scenario | 2026-11-28 pass A | 2026-11-28 pass B | Allocated | 2026-11-23 pass A | 2026-11-23 pass B |
|---|---:|---:|---:|---:|---:|
| Hit | 565.6 ns | 564.1 ns | 560 B | 594.3 ns | 585.2 ns |
| Miss | 147.6 ns | 163.0 ns | 112 B | 156.1 ns | 156.9 ns |
| Plural | 640.0 ns | 659.2 ns | 544 B | 704.7 ns | 734.8 ns |

Formatting costs hundreds of nanoseconds and about 1 KB per operation because it parses the
template and formats into a new string. A hit through the localizer adds allocation on top of
the raw provider lookup; a miss is cheaper because it returns the key path without formatting.

## What the numbers mean

- **In-process lookups are tens of nanoseconds.** Memory and loaded JSON/XML steady-state lookups are
  in the same order of magnitude. The provider's table shape and key distribution dominate.
- **Core adds formatting and fallback, not I/O.** Exact, miss, and fallback paths are hundreds of
  nanoseconds and tens to hundreds of bytes per operation. A database or translation provider is
  thousands of times more expensive than this layer.
- **First load is a cold-path cost.** JSON/XML parsing at 10,000 keys is measured in milliseconds and
  megabytes of allocation; warm the catalog before a latency-sensitive start if cold start matters.
- **SQLite in-memory is still a database path.** Per-call connection and query cost about 93–124 µs
  per lookup in these runs, even with an in-memory database. A network database adds network latency
  on top. Cache above the provider or reduce the number of fallback steps.
- **Diagnostics are observer-paid.** With no listeners, the overhead is in the sub-microsecond range.
  With activity and meter listeners recording, the cost rises by roughly one to one-and-a-half orders
  of magnitude in this workload (33–51× observed across the four legs). This is the intended
  listener-guard design, not a reason to avoid instrumentation in production; budget for it when
  high-cardinality recording is enabled.
- **The store bridge is cheap to create and cheap to read.** Creating a localizer and reading through
  the store bridge are sub-microsecond operations on the measured in-process store. A database-backed
  store pays its own query cost.

## Caveats

- These are **two runs per runtime on one machine**, not a distribution. Run-to-run gaps were as
  large as the cross-runtime gaps in several scenarios (for example, net11 store bridge indexer
  341 → 443 ns, while net10 SQLite fell 205 → 136 µs). Use the medians as an order-of-magnitude
  shape, not as a guarantee.
- The harness reports min/median/max across blocks, not p95/p99. For tail-sensitive planning, measure
  your own production path and record percentiles.
- Server GC was off and the machine had 12 logical processors. Different hardware, power state, GC
  mode, background load, or runtime patch level changes the numbers.
- The SQLite measurement uses an in-memory database and a per-call connection. It does not measure
  file I/O, WAL settings, network databases, or connection-pool warm-up.
- The file measurements use small generated fixtures, not your catalog. Template length, key length,
  encoding, and the number of cultures all affect parse time and allocation.
- The tests are non-gating. They assert positive finite measurements, not thresholds; a green test
  run is not a performance budget.

## Reproducing and interpreting a change

1. Run the command above on a quiet machine with a Release build.
2. Capture `ENV`, `RESULT`, and `NOTE` lines in a file.
3. Run it a second time and compare medians scenario by scenario, not just the fastest row.
4. Change one thing (provider, catalog size, cache, listener) and repeat.
5. Prefer the structural explanation in [Performance](03-performance.md) when a number moves; the
   measurement explains the cost, not the reason.

Useful runtime signals for production are already defined: `localization.lookup.duration`,
`localization.lookup.hits`, `localization.lookup.misses`, `localization.fallback.steps`, and the
translation request/cache/duration instruments under the `Jeninnet.Localization` meter. They are
listener-guarded as well.

## Related documentation

- [Performance](03-performance.md)
- [Diagnostics and observability](../02-guides/14-diagnostics-and-observability.md)
- [Observability cookbook](08-observability-cookbook.md)
- [Deployment](01-deployment.md)
- [EF Core store schema](06-ef-core-store-schema.md)
- [Known limitations](../03-reference/10-known-limitations.md)
- [Testing your localization](../02-guides/15-testing-your-localization.md)

## License

MIT — see [`LICENSE`](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/LICENSE).
