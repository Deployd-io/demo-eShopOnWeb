using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Microsoft.eShopWeb.Infrastructure;

public static class Dependencies
{
	private static readonly Microsoft.Extensions.Logging.ILogger _logger = Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;
    public static void ConfigureServices(IConfiguration configuration, IServiceCollection services)
    {
		_logger.LogDebug(">>> Entering ConfigureServices(configuration={Configuration},services={Services})", configuration, services);
        bool useOnlyInMemoryDatabase = false;
        if (configuration["UseOnlyInMemoryDatabase"] != null)
        {
            useOnlyInMemoryDatabase = bool.Parse(configuration["UseOnlyInMemoryDatabase"]!);
			_logger.LogDebug("ConfigureServices(configuration={Configuration},services={Services}): useOnlyInMemoryDatabase → {UseOnlyInMemoryDatabase}", configuration, services, useOnlyInMemoryDatabase);
        }

        if (useOnlyInMemoryDatabase)
        {
            services.AddDbContext<CatalogContext>(c =>
               c.UseInMemoryDatabase("Catalog"));
         
            services.AddDbContext<AppIdentityDbContext>(options =>
                options.UseInMemoryDatabase("Identity"));
        }
        else
        {
            // use real database
            // Requires LocalDB which can be installed with SQL Server Express 2016
            // https://www.microsoft.com/en-us/download/details.aspx?id=54284
            services.AddDbContext<CatalogContext>(c =>
                c.UseSqlServer(configuration.GetConnectionString("CatalogConnection")));

            // Add Identity DbContext
            services.AddDbContext<AppIdentityDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection")));
				_logger.LogDebug("<<< Exiting ConfigureServices(configuration={Configuration},services={Services})", configuration, services);
        }
		_logger.LogInformation("ConfigureServices(configuration={Configuration}, services={Services}): CUSTOM-AUDIT[9ebbdf]: Change management operation performed", configuration, services);
    }
}
