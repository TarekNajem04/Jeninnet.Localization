//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using Jeninnet.Localization.Abstractions.Store;
using Jeninnet.Localization.Providers.Database.EntityFrameworkCore.Extensions;
using Jeninnet.Localization.Sample.AdminAuthorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

const string AdminPolicy = "CatalogAdmin";
const string AdminRole = "catalog-admin";
const string DemoAuthenticationScheme = "DemoHeader";
const string SelfTestArgument = "--self-test";

var selfTest = args.Contains(SelfTestArgument, StringComparer.Ordinal);

var builder = WebApplication.CreateBuilder(args);

// Sample-only authentication. Replace this scheme with the host's real authentication
// (JWT bearer, cookies, or OIDC); the authorization recipe does not depend on it.
builder.Services
    .AddAuthentication(DemoAuthenticationScheme)
    .AddScheme<AuthenticationSchemeOptions, DemoHeaderAuthenticationHandler>(
        DemoAuthenticationScheme,
        static _ => { });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(AdminPolicy, static policy => policy
        .RequireAuthenticatedUser()
        .RequireRole(AdminRole))
    // Fail closed: an endpoint without explicit authorization metadata still requires the admin
    // role. Public endpoints must opt out deliberately with AllowAnonymous().
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireRole(AdminRole)
        .Build());

if(selfTest) {
#pragma warning disable S1075 // The hermetic self-test binds to an ephemeral loopback port.
    builder.WebHost.UseUrls("http://127.0.0.1:0");
#pragma warning restore S1075
    var demoStore = new DemoResourceAdminStore();
    builder.Services.AddSingleton<ILocalizationStore>(demoStore);
    builder.Services.AddSingleton<IResourceAdminStore>(demoStore);
} else {
    var connectionString = builder.Configuration.GetConnectionString("LocalizationDb")
        ?? throw new InvalidOperationException(
            "Set ConnectionStrings:LocalizationDb to a SQL Server connection string, or run with --self-test.");
    builder.Services.AddEntityFrameworkLocalizationStore(connectionString);
}

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

var admin = app.MapGroup("/admin/catalogs")
    .RequireAuthorization(AdminPolicy);

admin.MapPut("/{resourceSet}/{culture}/{key}", static async Task<IResult> (
    string resourceSet,
    string culture,
    string key,
    EntryRequest request,
    ClaimsPrincipal user,
    ILocalizationStore store,
    CancellationToken cancellationToken) => {
        // The audit actor is the authenticated principal, never a client-supplied header.
        var actor = user.Identity?.Name;
        if(string.IsNullOrWhiteSpace(actor)) {
            return Results.Forbid();
        }

        var result = await store.RequireAdmin().CreateEntryAsync(
            resourceSet,
            culture,
            key,
            request.Value,
            new ResourceAdminOptions { Actor = actor },
            cancellationToken).ConfigureAwait(false);

        return result.Conflict is null
            ? Results.NoContent()
            : Results.Conflict(result.Conflict);
    });

// Intentionally mapped without RequireAuthorization: the fallback policy must still demand the
// admin role, which is what makes an accidentally unprotected endpoint fail closed.
app.MapGet("/admin/diagnostics", static (ClaimsPrincipal user) =>
    Results.Ok(new { user = user.Identity?.Name }));

app.MapGet("/health", static () => Results.Ok(new { status = "ok" })).AllowAnonymous();

if(selfTest) {
    return await RunSelfTestAsync(app).ConfigureAwait(false);
}

await app.RunAsync().ConfigureAwait(false);
return 0;

static async Task<int> RunSelfTestAsync(WebApplication application) {
    await application.StartAsync().ConfigureAwait(false);
    try {
        var server = application.Services.GetRequiredService<IServer>();
        var address = server.Features.Get<IServerAddressesFeature>()?.Addresses.FirstOrDefault()
            ?? throw new InvalidOperationException("The test server did not publish an address.");

        using var client = new HttpClient { BaseAddress = new Uri(address) };
        const string Endpoint = "/admin/catalogs/Bookstore/en/App.Title";
        var store = application.Services.GetRequiredService<IResourceAdminStore>();

        var audited = new List<ResourceAdminAuditEventArgs>();
        store.Audited += (_, args) => audited.Add(args);

        var anonymous = await PutAsync(client, Endpoint, "Anonymous").ConfigureAwait(false);
        var editor = await PutAsync(client, Endpoint, "Editor", user: "editor").ConfigureAwait(false);
        var fallback = await client.GetAsync("/admin/diagnostics").ConfigureAwait(false);
        var health = await client.GetAsync("/health").ConfigureAwait(false);
        var afterDenied = await store.GetStringAsync("Bookstore", "en", "App.Title").ConfigureAwait(false);
        var admin = await PutAsync(client, Endpoint, "Admin", user: "admin", role: AdminRole).ConfigureAwait(false);
        var afterAdmin = await store.GetStringAsync("Bookstore", "en", "App.Title").ConfigureAwait(false);

        var checks = new[] {
            (Name: "anonymous -> 401", Passed: anonymous == HttpStatusCode.Unauthorized),
            (Name: "authenticated non-admin -> 403", Passed: editor == HttpStatusCode.Forbidden),
            (Name: "unannotated endpoint -> 401", Passed: fallback.StatusCode == HttpStatusCode.Unauthorized),
            (Name: "AllowAnonymous endpoint -> 200", Passed: health.StatusCode == HttpStatusCode.OK),
            (Name: "denied calls did not mutate", Passed: afterDenied.ResourceNotFound),
            (Name: "admin -> 204", Passed: admin == HttpStatusCode.NoContent),
            (Name: "admin call mutated", Passed: !afterAdmin.ResourceNotFound && afterAdmin.Value == "Admin"),
            (Name: "audit actor is the principal", Passed: audited.Count == 1 && audited[0].Actor == "admin")
        };

        foreach(var (name, passed) in checks) {
            Console.WriteLine((passed ? "PASS " : "FAIL ") + name);
        }

        return checks.All(static check => check.Passed) ? 0 : 1;
    }
    finally {
        await application.StopAsync().ConfigureAwait(false);
    }
}

static async Task<HttpStatusCode> PutAsync(
    HttpClient client,
    string endpoint,
    string value,
    string? user = null,
    string? role = null) {
    using var request = new HttpRequestMessage(HttpMethod.Put, endpoint) {
        Content = JsonContent.Create(new EntryRequest(value))
    };

    if(user is not null) {
        request.Headers.Add("X-Demo-User", user);
    }

    if(role is not null) {
        request.Headers.Add("X-Demo-Role", role);
    }

    using var response = await client.SendAsync(request).ConfigureAwait(false);
    return response.StatusCode;
}
