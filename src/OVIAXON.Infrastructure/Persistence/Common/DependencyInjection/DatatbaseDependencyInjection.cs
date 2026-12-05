using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Persistence
{
    internal static class DatatbaseDependencyInjection
    {

        public static IServiceCollection AddDbConnectionProviders(this IServiceCollection services)
        {

            
            // --------------------------+ CONNECTION STRING BUILDERS =--------------------
            services.AddSingleton<
                IConnectionStringBuilderFactory<SqlServerOptions, SqlConnectionStringBuilder>,
                SqlServerConnectionStringBuilderFactory>();

            services.AddSingleton<
                IConnectionStringBuilderFactory<PostgreSqlOptions, NpgsqlConnectionStringBuilder>,
                PostgreSqlConnectionStringBuilderFactory>();

            services.AddSingleton<
                IConnectionStringBuilderFactory<OracleOptions, OracleConnectionStringBuilder>,
                OracleConnectionStringBuilderFactory>();

            services.AddSingleton<
                IConnectionStringBuilderFactory<MySqlOptions, MySqlConnectionStringBuilder>,
                MySqlConnectionStringBuilderFactory>();

            services.AddSingleton<
                IConnectionStringBuilderFactory<SqliteOptions, SqliteConnectionStringBuilder>,
                SqliteConnectionStringBuilderFactory>();


            // --------------------------+ CONNECTION STRING BUILDERS =--------------------

            services.AddHostedService<SqliteDatabaseInitializer>();


            // --------------------------+ CONNECTION STRING BUILDERS =--------------------

            services.AddOptions<DatabaseOptions>()
                .BindConfiguration(DatabaseOptions.SectionName)
                .ValidateOnStart();

            // --------------------------+ CONNECTION STRING BUILDERS =--------------------

            services.AddSingleton<
                IDbConnectionFactory,
                DbConnectionFactory>();


            return services;

        }
        

    }
}
