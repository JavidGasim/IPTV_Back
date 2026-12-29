using IPTV_API.Middlewares;
using IPTV_Business.Services.Abstracts;
using IPTV_Business.Services.Concretes;
using IPTV_DataAccess.Data;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.ExternalApi.Concretes;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_DataAccess.Repositories.Concretes;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var jwtSettings = builder.Configuration.GetSection("Jwt");

var secretKey = builder.Configuration["Jwt:SecretKey"];

if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Length < 32)
{
    throw new InvalidOperationException(
        "JWT SecretKey must be at least 32 characters long.");
}

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),

            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null
            );
        }
    ));

builder.Services.AddHttpClient<IIptvApiClient, IptvApiClient>(client =>
{
    client.BaseAddress = new Uri("https://iptv-org.github.io/api/");
});

builder.Services.AddScoped<IAdminPasswordService, AdminPasswordService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<IActivityLogService, ActivityLogService>();
builder.Services.AddScoped<IActivityQueryService, ActivityQueryService>();

builder.Services.AddHttpClient<IGeoIpService, GeoIpService>();

builder.Services.AddScoped<IChannelSyncService, ChannelSyncService>();
builder.Services.AddScoped<IChannelDAL, ChannelDAL>();
builder.Services.AddScoped<IChannelService, ChannelService>();

builder.Services.AddScoped<ICountriesDAL, CountriesDAL>();
builder.Services.AddScoped<ICountrySyncService, CountrySyncService>();
builder.Services.AddScoped<ICountriesService, CountriesService>();

builder.Services.AddScoped<ILanguagesDAL, LanguagesDAL>();
builder.Services.AddScoped<ILanguageSyncService, LanguageSyncService>();

builder.Services.AddScoped<ICategoriesDAL, CategoryDAL>();
builder.Services.AddScoped<ICategorySyncService, CategorySyncService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<IFeedsDAL, FeedDAL>();
builder.Services.AddScoped<IFeedSyncService, FeedSyncService>();

builder.Services.AddScoped<ILogosDAL, LogosDAL>();
builder.Services.AddScoped<ILogosSyncService, LogosSyncService>();
builder.Services.AddScoped<ILogoService, LogoService>();

builder.Services.AddScoped<IStreamsDAL, StreamsDAL>();
builder.Services.AddScoped<IStreamsSyncService, StreamsSyncService>();
builder.Services.AddScoped<IStreamsService, StreamsManager>();

builder.Services.AddScoped<IGuidesDAL, GuidesDAL>();
builder.Services.AddScoped<IGuidesSyncService, GuidesSyncService>();

builder.Services.AddScoped<IBlocklistDAL, BlocklistDAL>();
builder.Services.AddScoped<IBlocklistSyncService, BlocklistSyncService>();

builder.Services.AddScoped<ICitiesDAL, CityDAL>();
builder.Services.AddScoped<ICitySyncService, CitySyncService>();

builder.Services.AddScoped<ISubdivisionsDAL, SubdivisionsDAL>();
builder.Services.AddScoped<ISubdivisionsSyncService, SubdivisionsSyncService>();

builder.Services.AddScoped<ITimezonesDAL, TimezonesDAL>();
builder.Services.AddScoped<ITimezonesSyncService, TimezonesSyncService>();

builder.Services.AddScoped<IRegionsDAL, RegionsDAL>();
builder.Services.AddScoped<IRegionsSyncService, RegionsSyncService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    // Render proxy-dən gələn məlumatları qəbul etmək üçün.
    // Etibarlı proxy siyahısı ayrıca konfiqurasiya edilməlidir.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddOpenApi();

builder.Services.AddMemoryCache();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var adminService = scope.ServiceProvider
        .GetRequiredService<IAdminService>();

    await adminService.EnsureOwnerExistsAsync();
}

app.UseForwardedHeaders();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("ReactPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<ActivityLoggingMiddleware>();

app.MapControllers();

app.Run();
