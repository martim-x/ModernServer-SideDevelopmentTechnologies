using DAL_Celebrity;
using DAL_Celebrity_MSSQL;
using Microsoft.Extensions.Options;
using Models;

public static class CelebritiesServiceCollectionExtensions
{
    public static WebApplicationBuilder AddCelebritiesConfiguration(
        this WebApplicationBuilder builder
    )
    {
        builder.Configuration.AddJsonFile(
            "Celebrities.config.json",
            optional: false,
            reloadOnChange: true
        );
        builder.Configuration.AddEnvironmentVariables();
        builder.Services.Configure<CelebritiesConfig>(
            builder.Configuration.GetSection("Celebrities")
        );
        return builder;
    }

    public static WebApplicationBuilder AddCelebritiesServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IRepository>(services =>
        {
            var settings = services.GetRequiredService<IOptions<CelebritiesConfig>>().Value;
            if (string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new InvalidOperationException(
                    "Set Celebrities:ConnectionString in Celebrities.config.json or Celebrities__ConnectionString."
                );
            return Repository.Create(settings.ConnectionString);
        });
        builder.Services.AddScoped<IRepository<Celebrity, Lifeevent>>(services =>
            services.GetRequiredService<IRepository>()
        );
        builder.Services.AddMemoryCache();
        builder.Services.AddSingleton<CountryCodes>();
        builder.Services.AddSingleton<CelebrityTitles>();
        return builder;
    }
}
