using CoffeeShopApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Microsoft.AspNetCore.Routing;

internal static class IdentityComponentsEndpointRouteBuilderExtensions
{
    public static IEndpointConventionBuilder MapAdditionalIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        var accountGroup = endpoints.MapGroup("/Account");

        accountGroup.MapPost("/Login", async (
            SignInManager<ApplicationUser> signInManager,
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] bool? rememberMe,
            [FromForm] string? returnUrl) =>
        {
            var result = await signInManager.PasswordSignInAsync(
                email, password, rememberMe == true, lockoutOnFailure: false);

            if (result.Succeeded)
                return Results.LocalRedirect(GetSafeReturnUrl(returnUrl));

            var error = result.IsLockedOut ? "locked" : "invalid";
            var safeReturn = Uri.EscapeDataString(GetSafeReturnUrl(returnUrl));
            return Results.LocalRedirect($"/Account/Login?error={error}&returnUrl={safeReturn}");
        });

        accountGroup.MapPost("/Register", async (
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] string confirmPassword,
            [FromForm] string surname,
            [FromForm] string firstName,
            [FromForm] string patronymic,
            [FromForm] int cityId,
            [FromForm] string? returnUrl) =>
        {
            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
                return Results.LocalRedirect("/Account/Register?error=password_mismatch");

            var user = new ApplicationUser
            {
                Surname = surname,
                FirstName = firstName,
                Patronymic = patronymic,
                CityId = cityId
            };

            await userStore.SetUserNameAsync(user, email, CancellationToken.None);
            var emailStore = (IUserEmailStore<ApplicationUser>)userStore;
            await emailStore.SetEmailAsync(user, email, CancellationToken.None);

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var codes = string.Join(',', result.Errors.Select(e => Uri.EscapeDataString(e.Code)));
                return Results.LocalRedirect($"/Account/Register?error=create&codes={codes}");
            }

            await EnsureRoleExistsAsync(roleManager, "User");
            await userManager.AddToRoleAsync(user, "User");
            await signInManager.SignInAsync(user, isPersistent: false);

            return Results.LocalRedirect(GetSafeReturnUrl(returnUrl));
        });

        accountGroup.MapPost("/Logout", async (
            SignInManager<ApplicationUser> signInManager,
            [FromForm] string? returnUrl) =>
        {
            await signInManager.SignOutAsync();
            return Results.LocalRedirect(GetSafeReturnUrl(returnUrl));
        });

        return accountGroup;
    }

    private static async Task EnsureRoleExistsAsync(RoleManager<IdentityRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
            await roleManager.CreateAsync(new IdentityRole(roleName));
    }

    private static string GetSafeReturnUrl(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl))
            return "/";

        if (Uri.TryCreate(returnUrl, UriKind.Absolute, out var absolute) &&
            (absolute.Scheme == Uri.UriSchemeHttp || absolute.Scheme == Uri.UriSchemeHttps))
        {
            var path = absolute.PathAndQuery;
            return string.IsNullOrEmpty(path) ? "/" : path;
        }

        if (returnUrl.StartsWith("//", StringComparison.Ordinal))
            return "/";

        if (!returnUrl.StartsWith('/'))
            returnUrl = "/" + returnUrl;

        return returnUrl;
    }
}
