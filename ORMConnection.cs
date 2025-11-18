using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace _4LvlCatTSQLvsEF;

public static class ORMConnection
{
    public static IServiceCollection AddInfraORMConnections(this IServiceCollection serviceCollection,
        IConfiguration configuration)
        {
            serviceCollection.AddDbContext<Ef_DbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("localConnection")));

            return serviceCollection;
        }
}
