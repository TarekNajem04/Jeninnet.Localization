# Jeninnet.Localization.Sample.AdminAuthorization

A runnable ASP.NET Core host that shows how to put the governed resource-administration store
behind fail-closed authorization. The library supplies the write contract; the host supplies
authentication, authorization, and the audit actor.

## What it demonstrates

- A named `CatalogAdmin` policy that requires an authenticated principal in the `catalog-admin` role.
- An ASP.NET Core fallback policy that applies the same requirement to endpoints without explicit
  authorization metadata, so a forgotten attribute fails closed. Public endpoints opt out with
  `AllowAnonymous()`.
- An admin endpoint that calls `store.RequireAdmin()` and passes the authenticated principal name in
  `ResourceAdminOptions.Actor`; the request body cannot choose the audit actor.
- A `--self-test` mode that proves the boundary without SQL Server, an identity provider, or network
  access beyond the loopback interface.

The sample-only `DemoHeader` authentication scheme maps `X-Demo-User` and `X-Demo-Role` headers to a
principal. Replace it with the host's real authentication (JWT bearer, cookies, or OIDC); the
authorization recipe does not depend on it.

## Run the self-test

From the repository root:

```bash
dotnet run --project samples/Jeninnet.Localization.Sample.AdminAuthorization -c Release -- --self-test
```

Expected result (ASP.NET Core request logging is also printed):

```text
PASS anonymous -> 401
PASS authenticated non-admin -> 403
PASS unannotated endpoint -> 401
PASS AllowAnonymous endpoint -> 200
PASS denied calls did not mutate
PASS admin -> 204
PASS admin call mutated
PASS audit actor is the principal
```

The self-test starts the host on an ephemeral loopback port, exercises the endpoints with an
in-memory governed store, and exits non-zero if any check fails.

## Run against SQL Server

Set `ConnectionStrings:LocalizationDb` in user secrets or an environment variable to a SQL Server
connection string for an existing EF Core store schema, then run without `--self-test`:

```bash
dotnet user-secrets set "ConnectionStrings:LocalizationDb" "<connection string>"
dotnet run --project samples/Jeninnet.Localization.Sample.AdminAuthorization -c Release
```

The sample does not create or migrate the schema. See
[EF Core store schema](../../docs/en/04-operations/06-ef-core-store-schema.md) for provisioning.

## Production checklist

- Replace `DemoHeaderAuthenticationHandler` with the host's real authentication scheme.
- Keep the fallback policy and the explicit policy on the admin route group; review every
  `AllowAnonymous()` call as a deliberate public surface.
- Use a write-capable database account only for the administration process.
- Require CSRF protection when admin endpoints accept cookie-authenticated requests.
- Persist audit accountability through `IResourceHistoryStore`; the in-process `Audited` event is a
  hook, not durable storage.

## Related documentation

- [Store administration authorization](../../docs/en/04-operations/02-security.md)
- [Resource sets and the store](../../docs/en/02-guides/06-resource-sets-and-store.md)
- [Audit and history](../../docs/en/02-guides/07-audit-and-history.md)

## License

MIT — see [`LICENSE`](../../LICENSE).
