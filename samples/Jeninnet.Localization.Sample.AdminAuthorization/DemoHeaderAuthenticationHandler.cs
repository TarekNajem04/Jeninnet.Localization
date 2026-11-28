//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Localization
// Licensed under the MIT License.
//
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Jeninnet.Localization.Sample.AdminAuthorization;

/// <summary>
/// Sample-only header authentication: maps <c>X-Demo-User</c> and <c>X-Demo-Role</c> to a
/// principal so the authorization recipe can run without an identity provider. Never use this
/// scheme in production; replace it with the host's real authentication.
/// </summary>
/// <param name="options">The authentication scheme options.</param>
/// <param name="logger">The logger factory.</param>
/// <param name="encoder">The URL encoder.</param>
public sealed class DemoHeaderAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder) {
    /// <inheritdoc/>
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() {
        if(!Request.Headers.TryGetValue("X-Demo-User", out var user) || string.IsNullOrWhiteSpace(user)) {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new List<Claim> {
            new(ClaimTypes.Name, user.ToString())
        };

        if(Request.Headers.TryGetValue("X-Demo-Role", out var role) && !string.IsNullOrWhiteSpace(role)) {
            claims.Add(new Claim(ClaimTypes.Role, role.ToString()));
        }

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
    }
}
