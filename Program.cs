using Microsoft.EntityFrameworkCore;
using Hangfire;
using Hangfire.SqlServer;
using Chat.Web.Data;
using Chat.Web.Helpers;
using Chat.Web.Hubs;
using GlobalCalendar.MVC.DAL;
using GlobalCalendar.MVC.DTO;
using GCC.DAL.Data.Configurations;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Services.AddControllersWithViews();
builder.Services.AddLogging();

//Session
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
/*builder.Services.AddDistributedMemoryCache();*/ // Use an appropriate distributed cache in a production environment
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Adjust the timeout as needed
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // ✅ Ensures Secure flag is set
    options.Cookie.SameSite = SameSiteMode.Strict; // Optional: adds CSRF protection

});
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("TBSConnStr")));
builder.Services.AddHangfire(config =>
    config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
          .UseSimpleAssemblyNameTypeSerializer()
          .UseRecommendedSerializerSettings()
          .UseSqlServerStorage(builder.Configuration.GetConnectionString("TBSConnStr"), new SqlServerStorageOptions
          {
              CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
              SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
              QueuePollInterval = TimeSpan.Zero,
              UseRecommendedIsolationLevel = true,
              UsePageLocksOnDequeue = true,
              DisableGlobalLocks = true
          }));

// Add the processing server as IHostedService
builder.Services.AddHangfireServer();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<TBSDAL>();
builder.Services.AddSingleton<CommonRepo>();
/*builder.Services.AddSingleton<EmailSenderService>();*/

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddSignalR();
builder.Services.AddTransient<IFileValidator, FileValidator>();

var app = builder.Build();
GCC.DAL.Data.Configurations.ConfigurationSettings._appconfiguration = builder.Services.BuildServiceProvider().GetService<IOptions<AppConfiguration>>();

/*await app.RunAsync();*/
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{

    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStaticFiles();

app.UseSession();
app.UseAuthentication();


// Register your custom middleware here
/*app.UseMiddleware<UserInfoMiddleware>();*/

app.UseRouting();
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");
app.UseHangfireDashboard();
app.UseEndpoints(endpoints =>
{
   /* endpoints.MapRazorPages();*/
    endpoints.MapControllers();
    //endpoints.MapHub<ChatHub>("/chatHub"); // Map the ChatHub to the /chat endpoint
    // Map the ChatHub to the /chat endpoint
    endpoints.MapHub<ChatHub>("/chatHub");
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

});

app.Run();





