using BPMService.Services;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RestSharp;
using SyscomBPM.Data;
using SyscomBPM.HrModels;
using SyscomBPM.Models;
using BPMService.NUPModels;
using BPMService.BpmProModels;
using BPMService.NUPModels;
using SyscomBPM.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
var nupConnectionString = builder.Configuration.GetConnectionString("NUPConnection") ?? throw new InvalidOperationException("Connection string 'NUPConnection' not found.");
var bpmProConnectionString = builder.Configuration.GetConnectionString("BPMProConnection") ?? throw new InvalidOperationException("Connection string 'BPMProConnection' not found.");
//var scheduleConectionString = builder.Configuration.GetConnectionString("ScheduleConection") ?? throw new InvalidOperationException("Connection string 'ScheduleConection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<OasDB>(options => options.UseSqlServer(connectionString));
builder.Services.AddDbContext<NupDb>(options => options.UseSqlServer(nupConnectionString));
builder.Services.AddDbContext<BpmProDB>(options => options.UseSqlServer(bpmProConnectionString));


#region 開發環境
/*builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer("Server=localhost;Initial Catalog=OAS_TIA;Persist Security Info=False;User ID=sa;Password=P@ssw0rd;Encrypt=False;TrustServerCertificate=True")); 
builder.Services.AddDbContext<OasDB>(options => options.UseSqlServer("Server=localhost;Initial Catalog=OAS_TIA;Persist Security Info=False;User ID=sa;Password=P@ssw0rd;Encrypt=False;TrustServerCertificate=True"));
builder.Services.AddDbContext<HrDB>(options => options.UseSqlServer("Server=localhost;Initial Catalog=HRIS_TIA;Persist Security Info=False;User ID=sa;Password=P@ssw0rd;Encrypt=False;TrustServerCertificate=True"));
*/
#endregion

#region 桃機環境
/*builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer("Server=localhost;Initial Catalog=OAS_TIA;Persist Security Info=False;User ID=NewType;Password=New@type;Encrypt=False;TrustServerCertificate=True"));
builder.Services.AddDbContext<OasDB>(options => options.UseSqlServer("Server=localhost;Initial Catalog=OAS_TIA;Persist Security Info=False;User ID=NewType;Password=New@type;Encrypt=False;TrustServerCertificate=True"));
builder.Services.AddDbContext<HrDB>(options => options.UseSqlServer("Server=localhost;Initial Catalog=HRIS_TIA;Persist Security Info=False;User ID=NewType;Password=New@type;Encrypt=False;TrustServerCertificate=True"));
*/
#endregion


builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddTransient<IMailService, MailService>();
builder.Services.AddScoped<IBpmQueryService, BPMService.Services.BpmQueryService>();
builder.Services.AddScoped<IBpmFileService, BPMService.Services.BpmFileService>();
builder.Services.AddScoped<IBpmService, BPMService.Services.BpmService>();
builder.Services.AddScoped<ISyncService, BPMService.Services.SyncService>();
//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

builder.Services.AddRazorPages();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SuperAdmin", policy => policy.RequireRole("SuperAdmin"));
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("Manager", policy => policy.RequireRole("Manager"));
    options.AddPolicy("Employee", policy => policy.RequireRole("Employee"));
    options.AddPolicy("Approver", policy => policy.RequireRole("Approver"));
    options.AddPolicy("Editor", policy => policy.RequireRole("Editor"));
});


builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings.
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings.
    options.User.AllowedUserNameCharacters =
    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = false;
});
builder.Services.AddRazorPages()
        .AddRazorPagesOptions(options =>
        {
            options.Conventions.AuthorizeFolder("/"); // Authorize all pages
            // options.Conventions.AuthorizeFolder("/Admin", "AdminPolicy"); // For specific policy
            // options.Conventions.AllowAnonymousToPage("/Login"); // Allow anonymous access to specific pages
            //options.Conventions.AuthorizeFolder("/Private");
            options.Conventions.AllowAnonymousToPage("/Identity/Account");
            //options.Conventions.AllowAnonymousToPage("/Identity/Account");
            options.Conventions.AllowAnonymousToPage("/Privacy");
            options.Conventions.AllowAnonymousToPage("/Error");
            options.Conventions.AllowAnonymousToPage("/Shared");

        });

builder.Services.AddAuthentication(options =>
{
    // Your authentication configuration
})
   .AddCookie(options =>
   {
       options.LoginPath = "/Identity/Account/Login";
       // You can also set options.AccessDeniedPath here
   });


builder.Services.ConfigureApplicationCookie(options =>
{
    // Cookie settings
    options.LoginPath = "/Identity/Account/Login"; // Set the login path
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.SlidingExpiration = true;
});

builder.Services.AddHttpClient();
builder.Services.AddControllers();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme);

builder.Services.AddEndpointsApiExplorer(); // Enables Swagger to discover your API endpoints
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    // API 服務簡介
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "桃園機場 BPM 流程引擎 API",
        Description = "提供給各子系統應用各申請單簽核流程作業串接應用",
        //TermsOfService = new Uri("https://igouist.github.io/"),
        Contact = new OpenApiContact
        {
            Name = "Albert Hsu",
            Email = "kl_hsu@syscom.com.tw",
            // Url = new Uri("https://igouist.github.io/about/"),
        }
        //License = new OpenApiLicense
        //{
        //    Name = "TEST",
        //    Url = new Uri("https://igouist.github.io/about/"),
        //}
    });
    //obj\Debug\net7.0\OASWeb.xml
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});
builder.Services.AddSingleton(new RestClient(new HttpClient()));

// 配置日誌
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddEventSourceLogger();
builder.Logging.AddFilter("Logs/oasweb-{Date}.txt", LogLevel.Debug); // 例如使用文件日誌


//Hangfire Service
//builder.Services.AddHangfire(config => {
//    config.UseInMemoryStorage();
//});

/*builder.Services.AddHangfire(configuration => configuration
.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
.UseSimpleAssemblyNameTypeSerializer()
.UseRecommendedSerializerSettings()
.UseSqlServerStorage(scheduleConectionString, new SqlServerStorageOptions
{
    CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
    QueuePollInterval = TimeSpan.Zero,
    UseRecommendedIsolationLevel = true,
    DisableGlobalLocks = true
}));*/
//builder.Services.AddHangfire(config => {
//    config.UseInMemoryStorage();
//});
//註冊hangfire要使用的伺服器，伺服器就是上面所寫的使用記憶體當伺服器
//builder.Services.AddHangfireServer();
builder.WebHost.UseKestrel(options =>
{
    options.Limits.MaxRequestLineSize = int.MaxValue;
    options.Limits.MaxRequestBufferSize = int.MaxValue;
    options.Limits.MaxRequestBodySize = int.MaxValue;
});
builder.Services.Configure<FormOptions>(x =>
{
    x.ValueLengthLimit = int.MaxValue;
    x.MultipartBodyLengthLimit = int.MaxValue;
});

var app = builder.Build();
//HangFire Dashboard
//app.UseHangfireDashboard();
app.UseSwagger();
// Specify the Swagger JSON endpoint and set the route prefix so it doesn't use the root
//app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "BPM API V1"));
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    app.UseMigrationsEndPoint();
    app.UseDeveloperExceptionPage();
    //app.UseSwagger();
    //// Specify the Swagger JSON endpoint and set the route prefix so it doesn't use the root
    ////app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "BPM API V1"));
    //app.UseSwaggerUI();

}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.MapControllers();
app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
