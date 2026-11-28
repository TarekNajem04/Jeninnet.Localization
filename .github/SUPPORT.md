# Support

If you need help using **Jeninnet.Localization**, please follow these steps:

1. Read the documentation located in the `/docs` directory and the package READMEs under `/src` and `/integrations`.
2. Review the reference application in the `/samples` folder.
3. Open a GitHub Discussion if you have questions or need guidance.

For bugs or unexpected behavior:

- Please open a GitHub Issue and include as much detail as possible (steps to reproduce, expected behavior, environment info, etc.).

Supported versions are listed in [SECURITY.md](SECURITY.md) and on the
[compatibility page](https://tareknajem04.github.io/Jeninnet.Localization/en/03-reference/07-compatibility-and-versions.html).

## Supported versions

`1.0.0` is the current stable line. The latest stable minor receives fixes. Preview packages are
superseded when `1.0.0` publishes and should be upgraded; older stable minors follow the
compatibility policy.

## Issue triage

| Stage | Target |
|---|---|
| Acknowledge a new issue or discussion | 2 business days |
| Triage severity and affected versions | 5 business days |
| Critical or high fix / documented mitigation | 7 days |
| Moderate fix | 30 days |
| Low finding | Next scheduled release |

A useful report includes the package and version, target framework, host, provider, culture, catalog
shape, expected behavior, actual behavior, and a minimal reproduction. Reports without enough
information may be closed after 30 days with a request to reopen when reproduction details are
available.

## Patch releases

A patch release is backward-compatible and stays on the latest stable minor (`1.0.x`). Each patch:

1. has an issue or pull request with a regression test or a documented reason one is not feasible;
2. updates `CHANGELOG.md` and runs the full build, test, package-validation, consumer, and docs gates;
3. is packed and published through the same signed/provenance workflow as the stable release; and
4. records any new compatibility or security evidence before the tag is created.

A breaking public change is never a patch: it requires a major-version decision, a baseline update,
a migration note, and a package-graph review.

## Security reports

Do not open a public issue for a suspected vulnerability. Use GitHub Security Advisories as
described in [SECURITY.md](SECURITY.md). Security reports are triaged privately and disclosed only
after a patched release or agreed mitigation is available.
