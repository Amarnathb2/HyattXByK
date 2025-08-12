using CMS.EmailEngine;
using Hyatt;
using Hyatt.Components;
using Hyatt.Helpers;
using Hyatt.MemberCustomization;
using Hyatt.Services;
using Kentico.Activities.Web.Mvc;
using Kentico.Content.Web.Mvc.Routing;
using Kentico.Membership;
using Kentico.OnlineMarketing.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;
using Kentico.Xperience.Cloud;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net.Mime;
using System.Text;
using XperienceCommunity.SqlBrowser;
using XperienceCommunity.SqlBrowser.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddXperienceCloudApplicationInsights(builder.Configuration);

if (builder.Environment.IsQa() || builder.Environment.IsUat() || builder.Environment.IsProduction() || builder.Environment.IsEnvironment(CloudEnvironments.Custom))
{
    builder.Services.AddKenticoCloud(builder.Configuration);
    builder.Services.AddXperienceCloudSendGrid(builder.Configuration);
    builder.Services.AddXperienceCloudDataProtection(builder.Configuration);
}

builder.Services.AddKentico(features =>
{

    features.UsePageBuilder(new PageBuilderOptions
    {
        DefaultSectionIdentifier = ComponentIdentifiers.SINGLE_COLUMN_SECTION,
        RegisterDefaultSection = false,
        ContentTypeNames = new[]
        {
            Hyatt.HomePage.CONTENT_TYPE_NAME,
            Hyatt.PointsForParadise.CONTENT_TYPE_NAME,
            Hyatt.OurResorts.CONTENT_TYPE_NAME,
            Hyatt.Property.CONTENT_TYPE_NAME,
            Hyatt.OurTeam.CONTENT_TYPE_NAME,
            Hyatt.Registration.CONTENT_TYPE_NAME,
        }
    });
    features.UsePageBuilder();
    features.UseActivityTracking();
    features.UseWebPageRouting();
    features.UseEmailStatisticsLogging();
    features.UseEmailMarketing();
});
builder.Services.AddAuthentication();

builder.Services.AddControllersWithViews();
builder.Services.AddHyattServices();
builder.Services.AddSqlBrowser();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ISqlBrowserExporter, BrowserDownloadSqlExporter>();


builder.Services.AddXperienceCommunityLocalization();
builder.Services.AddIdentity<ExtendedApplicationUser, NoOpApplicationRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
    .AddUserStore<ApplicationUserStore<ExtendedApplicationUser>>()
    .AddRoleStore<NoOpApplicationRoleStore>()
    .AddUserManager<UserManager<ExtendedApplicationUser>>()
    .AddSignInManager<SignInManager<ExtendedApplicationUser>>();
builder.Services.AddXperienceSystemSmtp(options =>
{
    options.Server = new SmtpServer { Host = "smtp.server1.com", Port = 587 };
    options.Encoding = Encoding.UTF8;
    options.TransferEncoding = TransferEncoding.QuotedPrintable;
});
// Configures email sending using an SMTP server for the 'AcmeEmailChannel' email channel
builder.Services.AddXperienceChannelSmtp("AcmeEmailChannel", options =>
{
    options.Server = new SmtpServer { Host = "smtp.server2.com", Port = 587 };
});
// Loads the SmtpOptions configuration from configuration file sections
builder.Services.ConfigureSystemSmtpOptions(builder.Configuration.GetSection("SystemSmtpOptions"));
builder.Services.Configure<SmtpOptions>("AcmeEmailChannel", builder.Configuration.GetSection("AcmeSmtpOptions"));
var app = builder.Build();

app.InitKentico();

app.UseStaticFiles();

// IMPORTANT: UseRouting must come BEFORE UseKentico and Authentication/Authorization
//app.UseRouting();

app.UseCookiePolicy();

app.UseAuthentication();
// app.UseAuthorization(); // uncomment if you use authorization

if (builder.Environment.IsQa() || builder.Environment.IsUat() || builder.Environment.IsProduction() || builder.Environment.IsEnvironment(CloudEnvironments.Custom))
{
    app.UseKenticoCloud();
}

app.UseKentico();

app.Kentico().MapRoutes();

app.MapControllerRoute(
   name: "error",
   pattern: "error/{code}",
   defaults: new { controller = "HttpErrors", action = "Error" }
);
// Route with culture segment like /en/home/index
app.MapControllerRoute(
    name: HyattConstants.DEFAULT_ROUTE_NAME,
    pattern: $"{{{WebPageRoutingOptions.LANGUAGE_ROUTE_VALUE_KEY}}}/{{controller}}/{{action}}",
    constraints: new
    {
        controller = HyattConstants.CONSTRAINT_FOR_NON_ROUTER_PAGE_CONTROLLERS
    }
);
app.MapControllerRoute(
    name: HyattConstants.DEFAULT_ROUTE_WITHOUT_LANGUAGE_PREFIX_NAME,
    pattern: "{controller}/{action}",
    constraints: new
    {
        controller = HyattConstants.CONSTRAINT_FOR_NON_ROUTER_PAGE_CONTROLLERS
    }
);
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=HomePage}/{action=Index}",
    constraints: new
    {
        controller = HyattConstants.CONSTRAINT_FOR_HOME_ROUTER_CONTROLLER
    }
);

//app.MapGet("/", context =>
//{
//    context.Response.Redirect("/home");
//    return Task.CompletedTask;
//});

// Default fallback route: handles "/", "/home", etc.
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=HomePage}/{action=Index}/{id?}");


app.Run();
