using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Helpers.Database
{
    public class DatabaseHelpers
    {


        //*************************************************************************************//

        public static async Task<byte[]> GetBytesAsync(int ordinal, SqlDataReader reader, CancellationToken ct = default!)
        {

            MemoryStream destination = new MemoryStream();
            await using Stream source = reader.GetStream(ordinal); // stream from DB
            var buffer = ArrayPool<byte>.Shared.Rent(81920);
            try
            {
                int read;
                while ((read = await source.ReadAsync(buffer.AsMemory(0, 81920), ct).ConfigureAwait(false)) > 0)
                {
                    await destination.WriteAsync(buffer.AsMemory(0, read), ct).ConfigureAwait(false);
                }
                //await destination.FlushAsync(cancellationToken).ConfigureAwait(false);
                Console.WriteLine(destination.Length.ToString());

                return destination.ToArray(); ;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //return (T)(object)Array.Empty<byte>();
                return destination.ToArray();

            }


        }

        public static T Get<T>(/*this*/ DbDataReader reader, string columnName, T defaultValue = default!)
        {
            // 1️⃣ تحقق من وجود العمود
            int ordinal;

            try
            {
                ordinal = reader.GetOrdinal(columnName);
            }
            catch (IndexOutOfRangeException indexOutOfRangeEx)
            {
                //secretManagerlogger.LogError(indexOutOfRangeEx)
                return defaultValue;
            }


            if (reader.IsDBNull(ordinal) && typeof(T) == typeof(byte[]))
                return defaultValue;

            try
            {

                if (typeof(T) == typeof(byte[]) || typeof(T) == typeof(Stream))
                {

                    MemoryStream ms = new();
                    const int chunkSize = 8192;
                    long offset = 0;
                    byte[] chunk = new byte[chunkSize];
                    long bytesRead = 0;
                    while ((bytesRead = reader.GetBytes(ordinal, offset, chunk, 0, chunkSize)) > 0)
                    {

                        ms.Write(chunk, 0, (int)bytesRead);
                        offset += bytesRead;

                    }
                    ms.Position = 0;
                    return (T)(object)ms.ToArray();


                    /*byte[] i = SafeGetAsync(ordinal, readey).GetAwaiter().GetResult();
                    Console.WriteLine($"[Get] Reading bytes: Offset = {i}, The I is = {JsonSerializer.Serialize(i)}");
                    Console.ReadKey();
                    return (T)(object)i.ToArray();*/

                }

                // ✅ محاولة القراءة المباشرة لأي نوع آخر (int, string, bool, double, Guid, DateTime, ...)
                return reader.GetFieldValue<T>(ordinal);

            }
            catch (InvalidCastException)
            {
                // 🔁 محاولة تحويل ذكي عند اختلاف الأنواع (مثل decimal → double)

                //if (typeof(T) == typeof(decimal))
                //    return defaultValue;

                try
                {
                    object? val = reader.GetValue(ordinal);
                    if (val is not null)
                    {
                        return (T)Convert.ChangeType(val, typeof(T));
                    }
                }
                catch
                {
                    // تجاهل التحويلات الفاشلة
                }
                return defaultValue;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Get Warning] Column: {columnName}, Error: {ex.Message}");
                return defaultValue;
            }

        }

        public static void PrintUserInfo(Entities.User user)
        {

            Console.WriteLine($@"
===================================================================================
                                  USER {user.ID} DETAILS
===================================================================================

USER_ID                  : {user.ID}
USER_GUID                : {user.GUID}

FIRST_NAME               : {user.FirstName?.ToUpper() ?? ""}
LAST_NAME                : {user.LastName?.ToUpper() ?? ""}
DISPLAY_NAME             : {user.DisplayName?.ToUpper() ?? ""}
BIO                      : {user.Bio?.ToUpper() ?? ""}

GENDER                   : 
BIRTH_DATE               : {user.BirthDate:yyyy-MM-dd}
AGE                      : {user.Age}

REQUEST                  : {user.Request}
ENTITY                   : {user.Entity}

CREATED_AT               : {user.CreatedAt:yyyy-MM-dd HH:mm:ss}
UPDATED_AT               : {user.UpdatedAt:yyyy-MM-dd HH:mm:ss}
USER_STATUS              : 
USER_UPDATED_BY          : {user.UpdatedBy}

============             =                                         ================                   
===================================================================================
");
        }


        public class clsPasswordOperations
        {

            /*public async Task<(App.ClsApplication?, bool)> VerifyUserDetails_SQLS(string email, string enteredPassword, CancellationToken cancellationToken = default)
            {

                if (string.IsNullOrEmpty(email)) 
                { return (null, false); }

                string? SelectQuery_findMaxRecordsByEmail = ("SelectQuery_findMaxRecordsByEmail");

                try
                {

                    await using DbConnection connection = new SqlConnection();
                    await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
                    await using var command = connection.CreateCommand();

                    command.CommandText = SelectQuery_findMaxRecordsByEmail;
                    command.CommandType = CommandType.Text;
                    command.CommandTimeout = 7;

                    char prefix = '@';

                    var parameter1 = command.CreateParameter();
                    parameter1.ParameterName = prefix + "Email";
                    parameter1.Value = email.Trim();
                    parameter1.DbType = DbType.String;

                    var parameter2 = command.CreateParameter();
                    parameter2.ParameterName = prefix + "EmailPrimaryFlag";
                    parameter2.Value = App.EmailPrimaryFlag;
                    parameter2.DbType = DbType.Int64;

                    var parameter3 = command.CreateParameter();
                    parameter3.ParameterName = prefix + "PasswordPrimaryFlag";
                    parameter3.Value = App.PasswordPrimaryFlag;
                    parameter3.DbType = DbType.Int64;

                    var parameter4 = command.CreateParameter();
                    parameter4.ParameterName = prefix + "PhonePrimaryFlag";
                    parameter4.Value = App.PhonePrimaryFlag;
                    parameter4.DbType = DbType.Int64;

                    command.Parameters.Add(parameter1);
                    command.Parameters.Add(parameter2);
                    command.Parameters.Add(parameter3);
                    command.Parameters.Add(parameter4);

                    await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken).ConfigureAwait(false);

                    byte[] storedHash;
                    byte[] storedSalt;
                    int iterations;
                    int memoryKb;
                    int parallelism;

                    if (!reader.HasRows) { return (null, false); }
                    App.ClsApplication? obj;
                    if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        storedHash = await reader.GetFieldValueAsync<byte[]>(reader.GetOrdinal(App.HashedPassword_MapName), cancellationToken).ConfigureAwait(false);
                        storedSalt = await reader.GetFieldValueAsync<byte[]>(reader.GetOrdinal(App.PasswordSalt_MapName), cancellationToken).ConfigureAwait(false);
                        iterations = reader.GetInt32(reader.GetOrdinal(App.Iterations_MapName));
                        memoryKb = reader.GetInt32(reader.GetOrdinal(App.MemoryKb_MapName));
                        parallelism = reader.GetInt32(reader.GetOrdinal(App.Parallelism_MapName));

                        obj = App.ClsApplication.CreateApplicationFromReader2(reader);
                        if (!Argon2iRecord.VerifyPasswordArgon2id(enteredPassword, storedHash, storedSalt, iterations, memoryKb, parallelism))
                        {
                            return (obj, false);
                        }

                        App.ClsApplication.PrintClassInfo(obj);

                        return (obj, true);
                    }

                    return (null, true);

                }
                catch (DbException ex)
                {
                    Console.WriteLine(ex);
                    Console.WriteLine("Database unreachable. Please try again later.");
                    return (null, false);
                }


            }

            public async Task<(PasswordSecretReference?, bool)> VerifyUserDetails(string email, string enteredPassword, CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (string.IsNullOrEmpty(email)) { return (null, false); }

                string SelectQuery_findRecordsByEmail = @$"
SELECT 
u.{App.UserID_DBName} AS {App.UserID_MapName},
u.{App.UserGUID_DBName} AS {App.UserGUID_MapName},
u.{App.FirstName_DBName} AS {App.FirstName_MapName},
u.{App.LastName_DBName} AS {App.LastName_MapName},
u.{App.Gender_DBName} AS {App.Gender_MapName},
u.{App.BirthDate_DBName} AS {App.BirthDate_MapName},
u.{App.Age_DBName} AS {App.Age_MapName},
u.{App.UserCreatedAt_DBName} AS {App.UserCreatedAt_MapName},
u.{App.UserUpdatedAt_DBName} AS {App.UserUpdatedAt_MapName},
u.{App.UserStatus_DBName} AS {App.UserStatus_MapName},
u.{App.UserUpdatedBy_DBName} AS {App.UserUpdatedBy_MapName},

e.{App.EmailID_DBName} AS {App.EmailID_MapName},
e.{App.EmailGUID_DBName} AS {App.EmailGUID_MapName},
e.{App.Email_DBName} AS {App.Email_MapName},
e.{App.EmailUserID_DBName} AS {App.EmailUserID_MapName},
e.{App.EmailCreatedAt_DBName} AS {App.EmailCreatedAt_MapName},
e.{App.EmailUpdatedAt_DBName} AS {App.EmailUpdatedAt_MapName},
e.{App.EmailStatus_DBName} AS {App.EmailStatus_MapName},

ps.{App.PasswordID_DBName} AS {App.PasswordID_MapName},
ps.{App.PasswordGUID_DBName} AS {App.PasswordGUID_MapName},
ps.{App.HashedPassword_DBName} AS {App.HashedPassword_MapName},
ps.{App.PasswordSalt_DBName} AS {App.PasswordSalt_MapName},
ps.{App.Iterations_DBName} AS {App.Iterations_MapName},
ps.{App.MemoryKb_DBName} AS {App.MemoryKb_MapName},
ps.{App.Parallelism_DBName} AS {App.Parallelism_MapName},
ps.{App.PasswordUserID_DBName} AS {App.PasswordUserID_MapName},
ps.{App.PasswordCreatedAt_DBName} AS {App.PasswordCreatedAt_MapName},
ps.{App.PasswordUpdatedAt_DBName} AS {App.PasswordUpdatedAt_MapName},
ps.{App.PasswordStatus_DBName} AS {App.PasswordStatus_MapName},

ph.{App.PhoneID_DBName} AS {App.PhoneID_MapName},
ph.{App.PhoneGUID_DBName} AS {App.PhoneGUID_MapName},
ph.{App.Phone_DBName} AS {App.Phone_MapName},
ph.{App.PhoneUserID_DBName} AS {App.PhoneUserID_MapName},
ph.{App.PhoneCreatedAt_DBName} AS {App.PhoneCreatedAt_MapName},
ph.{App.PhoneUpdatedAt_DBName} AS {App.PhoneUpdatedAt_MapName},
ph.{App.PhoneStatus_DBName} AS {App.PhoneStatus_MapName}

FROM {App.Users_Table_DBName} u
INNER JOIN {App.Emails_Table_DBName} e 
    ON u.{App.UserID_DBName} = e.{App.EmailUserID_DBName}
INNER JOIN {App.Passwords_Table_DBName} ps 
    ON u.{App.UserID_DBName} = ps.{App.PasswordUserID_DBName}
INNER JOIN {App.Phones_Table_DBName} ph 
    ON u.{App.UserID_DBName} = ph.{App.PhoneUserID_DBName}

WHERE e.{App.Email_DBName} = @Email
AND (e.{App.EmailStatus_DBName} & @EmailPrimaryFlag) = @EmailPrimaryFlag
AND (ps.{App.PasswordStatus_DBName} & @PasswordPrimaryFlag) = @PasswordPrimaryFlag
AND (ph.{App.PhoneStatus_DBName} & @PhonePrimaryFlag) = @PhonePrimaryFlag;
";

                try
                {

                    DbConnectionOptions version = new DbConnectionOptions
                    {
                        Engine = EnterpriseSqlHelper.DatabaseEngine.SqlServerOptions,
                        ConnectionString = "Server=.;Database=MyDb;Trusted_Connection=True;TrustServerCertificate=True;",
                        ConnectionTimeoutSeconds = 15
                    };

                    EnterpriseSqlHelper.IDbConnectionFactory factory = new DatabaseConfiguration.DbConnectionFactory(version);

                    using var connection = factory.CreateAndOpenConnection();
                    await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
                    using var command = factory.CreateCommand(connection,
                        "SELECT * FROM Users WHERE UserId = @UserId AND IsActive = @IsActive",
                        CommandType.Text,
                        60);

                    command.Add_NON_NullableParameter<string>("Email", email.Trim(), DbType.String);
                    command.Add_NON_NullableParameter<string>("Email", email.Trim(), DbType.String);
                    command.Add_NON_NullableParameter<string>("description", "HELLO WORLD!.", DbType.AnsiString);

                    using (DbDataReader readey = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        byte[] passwordHash;
                        byte[] salt;
                        int iterations;
                        int memoryKb;
                        int parallelism;

                        if (!readey.HasRows)
                        {
                            return (null, false);
                        }

                        Entities.ProfileStoreChain? obj;
                        if (await readey.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            var phc = await readey.GetFieldValueAsync<string>(readey.GetOrdinal(Tables.PasswordColumns.password_hash_phc), cancellationToken);

                            PHC_Factory.PhcArgon2Parser.TryDecodePhcBase64(Encoding.Unicode.GetString(passwordHash), out byte[]? parsed);

                            obj = App.ClsApplication.CreateApplicationFromReader(readey);
                            Argon2idFactory.Argon2IdHashResult? hashResult = new Argon2idFactory.Argon2IdHashResult?();
                            if (!Argon2idFactory.Argon2IdFactory.TryParsePhc(passwordHash.ToString(), hashResult).VerifyPasswordArgon2id(enteredPassword, passwordHash, salt, iterations, memoryKb, parallelism))
                            {
                                return (obj, false);
                            }

                            App.ClsApplication.PrintClassInfo(obj);

                            return (obj, true);

                        }
                    }

                        

                    return (null, true);

                }
                catch (DbException ex)
                {
                    Console.WriteLine(ex);
                    Console.WriteLine("Database unreachable. Please try again later.");
                    return (null, false);
                }

            }

            public static bool VerifyPassword(string enteredPassword, App.ClsApplication obj)
            {
                if (obj == null || obj.HashedPassword == null || obj.PasswordSalt == null || obj.Iterations == null || obj.MemoryKb == null || obj.Parallelism == null)
                {
                    return false;
                }

                byte[] storedHash = (byte[])obj.HashedPassword;
                byte[] storedSalt = (byte[])obj.PasswordSalt;
                int iterations = (int)obj.Iterations;
                int memoryKb = (int)obj.MemoryKb;
                int parallelism = (int)obj.Parallelism;

                return Argon2iRecord.VerifyPasswordArgon2id(enteredPassword, storedHash, storedSalt, iterations, memoryKb, parallelism);
            }

            public static async Task<bool> CreateUserPasswordByID(string plainPassword, long? UserId, Guid? UserGuid, CancellationToken cancellationToken = default, int size = Argon2iRecord.DefaultSaltSize, int iterations = Argon2iRecord.DefaultIterations, int memoryKb = Argon2iRecord.DefaultMemoryKB, int parallelism = Argon2iRecord.DefaultParallelism, int hashLength = Argon2iRecord.DefaultHashSize)
            {
                if (plainPassword.Length < 4) { throw new Exception("The password is invalid!"); }
                if (UserId <= 0 || UserId == null || UserGuid == Guid.Empty || UserGuid == null) { throw new ArgumentNullException("The ID or GUID is invalid!"); }

                string InsertQuery_InsertNewPassword = @$"
INSERT INTO {App.Passwords_Table_DBName}
(
    {App.PasswordGUID_DBName},
    {App.UserID_DBName},
    {App.UserGUID_DBName},
    {App.HashedPassword_DBName},
    {App.PasswordSalt_DBName},
    {App.Iterations_DBName},
    {App.MemoryKb_DBName},
    {App.Parallelism_DBName},
    {App.PasswordCreatedAt_DBName},
    {App.PasswordUpdatedAt_DBName},
    {App.PasswordStatus_DBName}
)
VALUES
(
    @{App.PasswordGUID_MapName},
    @{App.PasswordUserID_MapName},
    @{App.PasswordUserGUID_MapName},
    @{App.HashedPassword_MapName},
    @{App.PasswordSalt_MapName},
    @{App.Iterations_MapName},
    @{App.MemoryKb_MapName},
    @{App.Parallelism_MapName},
    @{App.PasswordCreatedAt_MapName},
    @{App.PasswordUpdatedAt_MapName},
    @{App.PasswordStatus_MapName}
);";


                Guid PasswordGuid = Guid.NewGuid();
                byte[] byteSalt = Argon2iRecord.GenerateSalt(new byte[size]);
                byte[] bytePassword = Argon2iRecord.CreateHashPasswordArgon2id(plainPassword, byteSalt, iterations, memoryKb, parallelism, hashLength);
                try
                {
                    await using DbConnection connection = new SqlConnection("uhcj");
                    await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
                    await using var command = connection.CreateCommand(98);

                    command.CommandText = InsertQuery_InsertNewPassword;
                    command.CommandType = CommandType.Text;
                    command.CommandTimeout = App.CRUD_DefaultDbTimeout;

                    char prefix = App.SqlParameterPrefix(connection);

                    DbParameter AddParam(string name, object? value, DbType type)
                    {
                        var parameter1 = command.CreateParameter();
                        parameter1.ParameterName = prefix + name;
                        parameter1.Value = value ?? DBNull.Value;
                        parameter1.DbType = type;
                        return parameter1;
                    }

                    command.Parameters.Add(AddParam("Guid", PasswordGuid, DbType.Guid));
                    command.Parameters.Add(AddParam("UserId", UserId, DbType.Int64));
                    command.Parameters.Add(AddParam("Guid", UserGuid, DbType.Guid));
                    command.Parameters.Add(AddParam("HashedPassword", bytePassword, DbType.Binary));
                    command.Parameters.Add(AddParam("PasswordSalt", byteSalt, DbType.Binary));
                    command.Parameters.Add(AddParam("Iterations", Argon2iRecord.DefaultIterations, DbType.Int32));
                    command.Parameters.Add(AddParam("Memory_Kb", Argon2iRecord.DefaultMemoryKB, DbType.Int32));
                    command.Parameters.Add(AddParam("Parallelism", Argon2iRecord.DefaultParallelism, DbType.Int32));
                    command.Parameters.Add(AddParam("CreatedAt", DateTimeOffset.UtcNow, DbType.DateTimeOffset));
                    command.Parameters.Add(AddParam("UpdatedAt", DateTimeOffset.UtcNow, DbType.DateTimeOffset));
                    command.Parameters.Add(AddParam("Status", 2, DbType.Int64));

                    int row = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);

                    if (row <= 0) { return false; }
                    else { return true; }

                }
                catch (DbException ex)
                {
                    Console.WriteLine(ex);
                    Console.WriteLine("Database unreachable. Please try again later.");
                    return false;
                }


            }
            */

        }


        public class InfrastructureMethods
        {
            public static Entities.Email Hydrate(SqlDataReader dataReader)
            {

                return Entities.Email.ReconstituteFromDB(
                    dataReader.GetInt64(Tables.EmailColumns.ID),
                    dataReader.GetGuid(Tables.EmailColumns.guid),
                    dataReader.GetInt64(Tables.EmailColumns.account_id),
                    dataReader.GetGuid(Tables.EmailColumns.account_guid),
                    dataReader.GetInt64(Tables.EmailColumns.email_type),
                    dataReader.GetString(Tables.EmailColumns.email),
                    dataReader.GetString(Tables.EmailColumns.normalized_email),
                    dataReader.GetBoolean(Tables.EmailColumns.is_active),
                    dataReader.GetBoolean(Tables.EmailColumns.is_primary),
                    dataReader.GetBoolean(Tables.EmailColumns.is_verified),
                    dataReader.GetDateTime(Tables.EmailColumns.verified_at),
                    dataReader.GetDateTime(Tables.EmailColumns.created_at),
                    dataReader.GetDateTime(Tables.EmailColumns.updated_at),
                    dataReader.GetDateTime(Tables.EmailColumns.deleted_at),
                    dataReader.GetInt64(Tables.EmailColumns.status),
                    dataReader.GetRowVersion(Tables.EmailColumns.row_version)
                    );

            }

        }

    }

}
