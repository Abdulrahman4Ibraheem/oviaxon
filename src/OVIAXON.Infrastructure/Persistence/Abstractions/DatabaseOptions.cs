using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Persistence.Abstractions
{
    internal sealed class DatabaseOptions
    {

        private readonly IOptionsMonitor<DatabaseOptions> _optionsMonitor;
        private readonly ISecretResolver _secretResolver;

        private readonly IValidateOptions<MySqlOptions> _mySqlValidator = new MySqlOptionsValidator();

        private readonly IValidateOptions<OracleOptions> _oracleValidator = new OracleOptionsValidator();

        private readonly IValidateOptions<PostgreSqlOptions> _postgreSqlValidator = new PostgreSqlOptionsValidator();

        private readonly IValidateOptions<SqliteOptions> _sqliteValidator = new SqliteOptionsValidator();

        private readonly IValidateOptions<SqlServerOptions> _sqlServerValidator = new SqlServerOptionsValidator();


        public const string SectionName = "Database";

        // خاصية حاسمة: تحدد أي محرك سيتم استخدامه في التشغيل الحالي
        public DatabaseEngine ActiveDbEngineProvider { get; set; } = DatabaseEngine.SqlServer;

        public SqlServerOptions SqlServerOptions { get; init; } = new SqlServerOptions();

        public PostgreSqlOptions PostgreSqlOptions { get; init; } = new PostgreSqlOptions();

        public OracleOptions OracleOptions { get; init; } = new OracleOptions();

        public MySqlOptions MySqlOptions { get; init; } = new MySqlOptions();

        public SqliteOptions SqliteOptions { get; init; } = new SqliteOptions();



        public ValidateOptionsResult Validate()
        {
            
            return ActiveDbEngineProvider switch
            {
                DatabaseEngine.SqlServer =>
                    _sqlServerValidator.Validate(
                        null,
                        SqlServerOptions),

                DatabaseEngine.PostgreSql =>
                    _postgreSqlValidator.Validate(
                        null,
                        PostgreSqlOptions),

                DatabaseEngine.Oracle =>
                    _oracleValidator.Validate(
                        null,
                        OracleOptions),

                DatabaseEngine.MySql =>
                    _mySqlValidator.Validate(
                        null,
                        MySqlOptions),

                DatabaseEngine.Sqlite =>
                    _sqliteValidator.Validate(
                        null,
                        SqliteOptions),

                _ => ValidateOptionsResult.Fail(
                    "Unsupported database engine.")
            };
        }

    }

}
