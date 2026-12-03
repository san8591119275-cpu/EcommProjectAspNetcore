
using Ecomm_project2_1034.DataAccess.Data;
using Ecomm_project2_1034.DataAccess.Repository;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Utility;

using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

using Stripe;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// 1. DATABASE CONNECTION - SQL SERVER
// --------------------------------------------------

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "DefaultConnection is missing from configuration.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
        }));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();


// --------------------------------------------------
// 2. ASP.NET CORE IDENTITY
// --------------------------------------------------

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


// --------------------------------------------------
// 3. MVC AND RAZOR PAGES
// --------------------------------------------------

builder.Services
    .AddControllersWithViews()
    .AddRazorRuntimeCompilation();

builder.Services.AddRazorPages();


// --------------------------------------------------
// 4. REPOSITORY REGISTRATION
// --------------------------------------------------

builder.Services.AddScoped<IUnitofWork, Unitofwork>();

builder.Services.AddScoped<IOrderHeaderRepository,
    OrderHeaderRepository>();

//builder.Services.AddScoped<IEmailSender, EmailSender>();


// --------------------------------------------------
// 5. STRIPE AND EMAIL SETTINGS
// --------------------------------------------------

builder.Services.Configure<StripeSettings>(
    builder.Configuration.GetSection("StripeSettings"));

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

StripeConfiguration.ApiKey =
    builder.Configuration["StripeSettings:SecretKey"];


// --------------------------------------------------
// 6. COOKIE SETTINGS
// --------------------------------------------------

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";

    options.AccessDeniedPath =
        "/Identity/Account/AccessDenied";

    options.LogoutPath =
        "/Identity/Account/Logout";

    options.Cookie.HttpOnly = true;
});


// --------------------------------------------------
// 7. GOOGLE AND FACEBOOK AUTHENTICATION
// --------------------------------------------------

// Keep Identity's default authentication schemes.
// Do not override them with CookieAuthenticationDefaults.

 

// --------------------------------------------------
// 8. SESSION MANAGEMENT
// --------------------------------------------------

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;
});


// --------------------------------------------------
// 9. TWILIO SMS SERVICE
// --------------------------------------------------

var twilioAccountSid =
    builder.Configuration["Twilio:AccountSid"];

var twilioAuthToken =
    builder.Configuration["Twilio:AuthToken"];

var twilioPhoneNumber =
    builder.Configuration["Twilio:PhoneNumber"];

if (!string.IsNullOrWhiteSpace(twilioAccountSid) &&
    !string.IsNullOrWhiteSpace(twilioAuthToken) &&
    !string.IsNullOrWhiteSpace(twilioPhoneNumber))
{
    builder.Services.AddSingleton<ISmsService>(
        new TwilioSmsService(
            twilioAccountSid,
            twilioAuthToken,
            twilioPhoneNumber));
}


// --------------------------------------------------
// 10. BUILD APPLICATION
// --------------------------------------------------

var app = builder.Build();


// --------------------------------------------------
// 11. HTTP REQUEST PIPELINE
// --------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();


// --------------------------------------------------
// 12. MVC ROUTING
// --------------------------------------------------

app.MapControllerRoute(
    name: "default",
    pattern: "{area=customer}/{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();


// --------------------------------------------------
// 13. RUN APPLICATION
// --------------------------------------------------

app.Run();
