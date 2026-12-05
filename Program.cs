using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using RecipePlanner.Data;
using RecipePlanner.Models;

var builder = WebApplication.CreateBuilder(args);

// Every page needs a signed-in user unless it says [AllowAnonymous] (the account pages do)
builder.Services.AddControllersWithViews(options => options.Filters.Add(new AuthorizeFilter()));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentHousehold, CurrentHousehold>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=recipes.db"));

// Accounts: username + password, kept simple (email is optional, added later for account recovery)
builder.Services
    .AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddClaimsPrincipalFactory<HouseholdClaimsFactory>()
    .AddDefaultTokenProviders();

// The login cookie: "remember me" lasts 60 days, renewed while you keep using the app
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromDays(60);
    options.SlidingExpiration = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Authentication (who are you, from the cookie) must run before authorization (are you allowed)
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Rotation}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
