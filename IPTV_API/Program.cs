using IPTV_Business.Services.Abstracts;
using IPTV_Business.Services.Concretes;
using IPTV_DataAccess.Data;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.ExternalApi.Concretes;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_DataAccess.Repositories.Concretes;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<IIptvApiClient, IptvApiClient>(client =>
{
    client.BaseAddress = new Uri("https://iptv-org.github.io/api/");
});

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
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("ReactPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
