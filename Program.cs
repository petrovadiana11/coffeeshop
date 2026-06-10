using CoffeeShopApp.Components.Account;
using CoffeeShopApp.Data;
using CoffeeShopApp.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

const string connectionString = "Data Source=coffeeshop.db";

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
})
.AddIdentityCookies();

builder.Services.AddDbContextFactory<CoffeeShopContext>(opt =>
    opt.UseSqlite(connectionString, sqlite => sqlite.MigrationsAssembly(typeof(CoffeeShopContext).Assembly.FullName))
        .UseLazyLoadingProxies());

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IDbContextFactory<CoffeeShopContext>>().CreateDbContext());

builder.Services.AddQuickGridEntityFrameworkAdapter();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<ImageUploadService>();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 0;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireDigit = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<CoffeeShopContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddAuthorization();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var factory = services.GetRequiredService<IDbContextFactory<CoffeeShopContext>>();
    await using var context = await factory.CreateDbContextAsync();
    await DatabaseInitializer.InitializeAsync(context, services);
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<CoffeeShopApp.Components.App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

app.Run();
