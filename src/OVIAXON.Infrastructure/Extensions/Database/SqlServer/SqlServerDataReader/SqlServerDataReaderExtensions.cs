
namespace OVIAXON.Domain.Extensions.SqlServerExtensions.SqlServerDataReaderExtensions
{
    public static class SqlServerDataReaderExtensions
    {
        // Validate – keep as simple helper
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Validate(this SqlDataReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);
        }

        // =========================================================================
        // TinyInt
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte GetTinyInt(this SqlDataReader reader, int ordinal)
            => reader.GetByte(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte? GetNullableTinyInt(this SqlDataReader reader, int ordinal)
        {
            SqlByte sqlByte = reader.GetSqlByte(ordinal);
            return sqlByte.IsNull ? null : sqlByte.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte GetTinyInt(this SqlDataReader reader, string columnName)
            => reader.GetByte(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte? GetNullableTinyInt(this SqlDataReader reader, string columnName)
            => reader.GetNullableTinyInt(reader.GetOrdinal(columnName));

        // =========================================================================
        // SmallInt
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short GetSmallInt(this SqlDataReader reader, int ordinal)
            => reader.GetInt16(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short? GetNullableSmallInt(this SqlDataReader reader, int ordinal)
        {
            SqlInt16 sqlInt16 = reader.GetSqlInt16(ordinal);
            return sqlInt16.IsNull ? null : sqlInt16.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short GetSmallInt(this SqlDataReader reader, string columnName)
            => reader.GetInt16(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short? GetNullableSmallInt(this SqlDataReader reader, string columnName)
            => GetNullableSmallInt(reader, reader.GetOrdinal(columnName));

        // =========================================================================
        // Int
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetInt(this SqlDataReader reader, int ordinal)
            => reader.GetInt32(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int? GetNullableInt(this SqlDataReader reader, int ordinal)
        {
            SqlInt32 sqlInt32 = reader.GetSqlInt32(ordinal);
            return sqlInt32.IsNull ? null : sqlInt32.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetInt(this SqlDataReader reader, string columnName)
            => reader.GetInt32(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int? GetNullableInt(this SqlDataReader reader, string columnName)
            => GetNullableInt(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // BigInt
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long GetBigInt(this SqlDataReader reader, int ordinal)
            => reader.GetInt64(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long? GetNullableBigInt(this SqlDataReader reader, int ordinal)
        {
            SqlInt64 sqlInt64 = reader.GetSqlInt64(ordinal);
            return sqlInt64.IsNull ? null : sqlInt64.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long GetBigInt(this SqlDataReader reader, string columnName)
            => reader.GetInt64(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long? GetNullableBigInt(this SqlDataReader reader, string columnName)
            => GetNullableBigInt(reader, reader.GetOrdinal(columnName));

        // =========================================================================
        // Bit
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBit(this SqlDataReader reader, int ordinal)
            => reader.GetBoolean(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool? GetNullableBit(this SqlDataReader reader, int ordinal)
        {
            SqlBoolean sqlBoolean = reader.GetSqlBoolean(ordinal);
            return sqlBoolean.IsNull ? null : sqlBoolean.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBit(this SqlDataReader reader, string columnName)
            => reader.GetBoolean(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool? GetNullableBit(this SqlDataReader reader, string columnName)
            => GetNullableBit(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // Real (float in C#)
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float GetReal(this SqlDataReader reader, int ordinal)
            => reader.GetFloat(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float? GetNullableReal(this SqlDataReader reader, int ordinal)
        {
            SqlSingle sqlSingle = reader.GetSqlSingle(ordinal);
            return sqlSingle.IsNull ? null : sqlSingle.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float GetReal(this SqlDataReader reader, string columnName)
            => reader.GetFloat(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float? GetNullableReal(this SqlDataReader reader, string columnName)
            => GetNullableReal(reader, reader.GetOrdinal(columnName));

        // =========================================================================
        // Float (double in C#)
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double GetFloat(this SqlDataReader reader, int ordinal)
            => reader.GetDouble(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double? GetNullableFloat(this SqlDataReader reader, int ordinal)
        {
            SqlDouble sqlDouble = reader.GetSqlDouble(ordinal);
            return sqlDouble.IsNull ? null : sqlDouble.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double GetFloat(this SqlDataReader reader, string columnName)
            => reader.GetDouble(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double? GetNullableFloat(this SqlDataReader reader, string columnName)
            => GetNullableFloat(reader, reader.GetOrdinal(columnName));

        // =========================================================================
        // Decimal / Money / SmallMoney
        // =========================================================================
        

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal? GetNullableDecimal(this SqlDataReader reader, int ordinal)
        {
            SqlDecimal sqlDecimal = reader.GetSqlDecimal(ordinal);
            return sqlDecimal.IsNull ? null : sqlDecimal.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal GetDecimal(this SqlDataReader reader, string columnName)
            => reader.GetDecimal(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal? GetNullableDecimal(this SqlDataReader reader, string columnName)
            => GetNullableDecimal(reader, reader.GetOrdinal(columnName));


        // Money (use SqlMoney for best performance)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal GetMoney(this SqlDataReader reader, int ordinal)
            => reader.GetDecimal(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal? GetNullableMoney(this SqlDataReader reader, int ordinal)
        {
            SqlMoney sqlMoney = reader.GetSqlMoney(ordinal);
            return sqlMoney.IsNull ? null : sqlMoney.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal GetMoney(this SqlDataReader reader, string columnName)
            => reader.GetDecimal(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal? GetNullableMoney(this SqlDataReader reader, string columnName)
            => GetNullableMoney(reader, reader.GetOrdinal(columnName));


        // SmallMoney (same as Money)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal GetSmallMoney(this SqlDataReader reader, int ordinal)
            => reader.GetDecimal(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal? GetNullableSmallMoney(this SqlDataReader reader, int ordinal)
        {
            SqlMoney sqlMoney = reader.GetSqlMoney(ordinal);
            return sqlMoney.IsNull ? null : sqlMoney.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal GetSmallMoney(this SqlDataReader reader, string columnName)
            => reader.GetDecimal(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal? GetNullableSmallMoney(this SqlDataReader reader, string columnName)
            => GetNullableSmallMoney(reader, reader.GetOrdinal(columnName));

        // =========================================================================
        // Date / Time / DateTime variants
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateOnly GetDate(this SqlDataReader reader, int ordinal)
            => DateOnly.FromDateTime(reader.GetDateTime(ordinal));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateOnly? GetNullableDate(this SqlDataReader reader, int ordinal)
        {
            SqlDateTime sqlDateTime = reader.GetSqlDateTime(ordinal);
            return sqlDateTime.IsNull ? null : DateOnly.FromDateTime(sqlDateTime.Value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateOnly GetDate(this SqlDataReader reader, string columnName)
            => DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal(columnName)));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateOnly? GetNullableDate(this SqlDataReader reader, string columnName)
            => GetNullableDate(reader, reader.GetOrdinal(columnName));



        // Time (no SqlTimeSpan – use GetTimeSpan which is already provider‑specific)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TimeSpan GetTime(this SqlDataReader reader, int ordinal)
            => reader.GetTimeSpan(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TimeSpan? GetNullableTime(this SqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetTimeSpan(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TimeSpan GetTime(this SqlDataReader reader, string columnName)
            => reader.GetTimeSpan(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TimeSpan? GetNullableTime(this SqlDataReader reader, string columnName)
            => GetNullableTime(reader, reader.GetOrdinal(columnName));


        // DateTime
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime GetDateTime(this SqlDataReader reader, int ordinal)
            => reader.GetDateTime(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime? GetNullableDateTime(this SqlDataReader reader, int ordinal)
        {
            SqlDateTime sqlDateTime = reader.GetSqlDateTime(ordinal);
            return sqlDateTime.IsNull ? null : sqlDateTime.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime GetDateTime(this SqlDataReader reader, string columnName)
            => reader.GetDateTime(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime? GetNullableDateTime(this SqlDataReader reader, string columnName)
            => GetNullableDateTime(reader, reader.GetOrdinal(columnName));


        // DateTime2 (alias for DateTime)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime GetDateTime2(this SqlDataReader reader, int ordinal)
            => reader.GetDateTime(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime? GetNullableDateTime2(this SqlDataReader reader, int ordinal)
        {
            SqlDateTime sqlDateTime = reader.GetSqlDateTime(ordinal);
            return sqlDateTime.IsNull ? null : sqlDateTime.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime GetDateTime2(this SqlDataReader reader, string columnName)
            => reader.GetDateTime(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime? GetNullableDateTime2(this SqlDataReader reader, string columnName)
            => GetNullableDateTime2(reader, columnName);


        // SmallDateTime (alias for DateTime)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime GetSmallDateTime(this SqlDataReader reader, int ordinal)
            => reader.GetDateTime(ordinal);


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime? GetNullableSmallDateTime(this SqlDataReader reader, int ordinal)
        {
            SqlDateTime sqlDateTime = reader.GetSqlDateTime(ordinal);
            return sqlDateTime.IsNull ? null : sqlDateTime.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime GetSmallDateTime(this SqlDataReader reader, string columnName)
            => reader.GetDateTime(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime? GetNullableSmallDateTime(this SqlDataReader reader, string columnName)
            => GetNullableSmallDateTime(reader, columnName);


        // DateTimeOffset (no SqlDateTimeOffset – use GetDateTimeOffset)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset GetDateTimeOffset(this SqlDataReader reader, int ordinal)
            => reader.GetDateTimeOffset(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset? GetNullableDateTimeOffset(this SqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetDateTimeOffset(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset GetDateTimeOffset(this SqlDataReader reader, string columnName)
            => reader.GetDateTimeOffset(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset? GetNullableDateTimeOffset(this SqlDataReader reader, string columnName)
            => GetNullableDateTimeOffset(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // UniqueIdentifier (Guid)
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid GetUniqueIdentifier(this SqlDataReader reader, int ordinal)
            => reader.GetGuid(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid? GetNullableUniqueIdentifier(this SqlDataReader reader, int ordinal)
        {
            SqlGuid sqlGuid = reader.GetSqlGuid(ordinal);
            return sqlGuid.IsNull ? null : sqlGuid.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid GetUniqueIdentifier(this SqlDataReader reader, string columnName)
            => reader.GetGuid(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid? GetNullableUniqueIdentifier(this SqlDataReader reader, string columnName)
            => GetNullableUniqueIdentifier(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // Strings (Char, VarChar, NChar, NVarChar, Text, NText, Xml, Json)
        // =========================================================================
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableString(this SqlDataReader reader, int ordinal)
        {
            SqlString sqlString = reader.GetSqlString(ordinal);
            return sqlString.IsNull ? null : sqlString.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetString(this SqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableString(this SqlDataReader reader, string columnName)
            => GetNullableString(reader, reader.GetOrdinal(columnName));

        // Char alias
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetChar(this SqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableChar(this SqlDataReader reader, int ordinal)
        {
            SqlString sqlString = reader.GetSqlString(ordinal);
            return sqlString.IsNull ? null : sqlString.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetChar(this SqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableChar(this SqlDataReader reader, string columnName)
            => reader.GetNullableChar(reader.GetOrdinal(columnName));

        
        // VarChar
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetVarChar(this SqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableVarChar(this SqlDataReader reader, int ordinal)
        {
            SqlString sqlString = reader.GetSqlString(ordinal);
            return sqlString.IsNull ? null : sqlString.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetVarChar(this SqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableVarChar(this SqlDataReader reader, string columnName)
            => reader.GetNullableString(reader.GetOrdinal(columnName));

        // NChar
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetNChar(this SqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableNChar(this SqlDataReader reader, int ordinal)
        {
            SqlString sqlString = reader.GetSqlString(ordinal);
            return sqlString.IsNull ? null : sqlString.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetNChar(this SqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableNChar(this SqlDataReader reader, string columnName)
            => reader.GetNullableString(reader.GetOrdinal(columnName));

        // NVarChar
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetNVarChar(this SqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableNVarChar(this SqlDataReader reader, int ordinal)
        {
            SqlString sqlString = reader.GetSqlString(ordinal);
            return sqlString.IsNull ? null : sqlString.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetNVarChar(this SqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableNVarChar(this SqlDataReader reader, string columnName)
            => reader.GetNullableString(reader.GetOrdinal(columnName));

        // Text
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetText(this SqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableText(this SqlDataReader reader, int ordinal)
        {
            SqlString sqlString = reader.GetSqlString(ordinal);
            return sqlString.IsNull ? null : sqlString.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetText(this SqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableText(this SqlDataReader reader, string columnName)
            => reader.GetNullableString(reader.GetOrdinal(columnName));

        // NText
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetNText(this SqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableNText(this SqlDataReader reader, int ordinal)
        {
            SqlString sqlString = reader.GetSqlString(ordinal);
            return sqlString.IsNull ? null : sqlString.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetNText(this SqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableNText(this SqlDataReader reader, string columnName)
            => reader.GetNullableString(reader.GetOrdinal(columnName));


        // Xml – use SqlXml for optimum performance
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetXml(this SqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableXml(this SqlDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal); 
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetXml(this SqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableXml(this SqlDataReader reader, string columnName)
            => GetNullableXml(reader, reader.GetOrdinal(columnName));


        // Json – remains SqlString
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetJson(this SqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableJson(this SqlDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetJson(this SqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableJson(this SqlDataReader reader, string columnName)
            => reader.GetNullableJson(reader.GetOrdinal(columnName));


        // =========================================================================
        // Binary (Binary, VarBinary, Image, RowVersion/Timestamp)
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetBinary(this SqlDataReader reader, int ordinal)
            => reader.GetBinary(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableBinary(this SqlDataReader reader, int ordinal)
        {
            SqlBinary sqlBinary = reader.GetSqlBinary(ordinal);
            return sqlBinary.IsNull ? null : sqlBinary.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetBinary(this SqlDataReader reader, string columnName)
            => reader.GetBinary(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableBinary(this SqlDataReader reader, string columnName)
            => GetNullableBinary(reader, reader.GetOrdinal(columnName));


        // VarBinary
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetVarBinary(this SqlDataReader reader, int ordinal)
            => reader.GetBinary(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableVarBinary(this SqlDataReader reader, int ordinal)
        {
            SqlBinary sqlBinary = reader.GetSqlBinary(ordinal);
            return sqlBinary.IsNull ? null : sqlBinary.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetVarBinary(this SqlDataReader reader, string columnName)
            => reader.GetBinary(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableVarBinary(this SqlDataReader reader, string columnName)
            => reader.GetNullableVarBinary(reader.GetOrdinal(columnName));


        // Image (obsolete – keep aliases)
        [Obsolete]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetImage(this SqlDataReader reader, int ordinal)
            => reader.GetBinary(ordinal);

        [Obsolete]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableImage(this SqlDataReader reader, int ordinal)
            => reader.GetNullableBinary(ordinal);

        [Obsolete]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetImage(this SqlDataReader reader, string columnName)
            => GetBinary(reader, columnName);

        [Obsolete]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableImage(this SqlDataReader reader, string columnName)
            => GetNullableBinary(reader, columnName);


        // RowVersion / Timestamp
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetRowVersion(this SqlDataReader reader, int ordinal)
            => reader.GetBinary(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableRowVersion(this SqlDataReader reader, int ordinal)
        {
            SqlBinary sqlBinary = reader.GetSqlBinary(ordinal);
            return sqlBinary.IsNull ? null : sqlBinary.Value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetRowVersion(this SqlDataReader reader, string columnName)
            => reader.GetBinary(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableRowVersion(this SqlDataReader reader, string columnName)
            => reader.GetNullableRowVersion(reader.GetOrdinal(columnName));


        // =========================================================================
        // Variant (object) – use GetValue for raw C# type
        // =========================================================================

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object GetVariant(this SqlDataReader reader, int ordinal)
        => reader.GetValue(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object? GetNullableVariant(this SqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetValue(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object GetVariant(this SqlDataReader reader, string columnName)
            => reader.GetValue(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object? GetNullableVariant(this SqlDataReader reader, string columnName)
            => GetNullableVariant(reader, reader.GetOrdinal(columnName));


        // Generic Variant
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetVariant<T>(this SqlDataReader reader, int ordinal)
            => reader.GetFieldValue<T>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableVariantStruct<T>(this SqlDataReader reader, int ordinal) where T : struct
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableVariantClass<T>(this SqlDataReader reader, int ordinal) where T : class?
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetVariant<T>(this SqlDataReader reader, string columnName)
            => reader.GetFieldValue<T>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableVariantStruct<T>(this SqlDataReader reader, string columnName) where T : struct
            => reader.GetNullableVariantStruct<T>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableVariantClass<T>(this SqlDataReader reader, string columnName) where T : class?
            => reader.GetNullableVariantClass<T>(reader.GetOrdinal(columnName));


        // =========================================================================
        // UDT (object) – keep as GetValue
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object GetUdt(this SqlDataReader reader, int ordinal)
            => reader.GetValue(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object? GetNullableUdt(this SqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetValue(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object GetUdt(this SqlDataReader reader, string columnName)
            => reader.GetValue(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static object? GetNullableUdt(this SqlDataReader reader, string columnName)
            => GetNullableUdt(reader, reader.GetOrdinal(columnName));


        // Generic UDT
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetUdt<T>(this SqlDataReader reader, int ordinal)
            => reader.GetFieldValue<T>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableUdtStruct<T>(this SqlDataReader reader, int ordinal) where T : struct
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableUdtClass<T>(this SqlDataReader reader, int ordinal) where T : class?
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetUdt<T>(this SqlDataReader reader, string columnName)
            => reader.GetFieldValue<T>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableUdtStruct<T>(this SqlDataReader reader, string columnName) where T : struct
            => reader.GetNullableUdtStruct<T>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableUdtClass<T>(this SqlDataReader reader, string columnName) where T : class?
            => reader.GetNullableUdtClass<T>(reader.GetOrdinal(columnName));


        // =========================================================================
        // Streaming helpers (sync) – kept because they return disposables
        // =========================================================================
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Stream? GetNullableStream(this SqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetStream(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Stream GetStream(this SqlDataReader reader, string columnName)
            => reader.GetStream(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Stream? GetNullableStream(this SqlDataReader reader, string columnName)
            => reader.GetNullableStream(reader.GetOrdinal(columnName));

        // =========================================================================== //
        // =========================================================================== //
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TextReader? GetNullableTextReader(this SqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetTextReader(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TextReader GetTextReader(this SqlDataReader reader, string columnName)
            => reader.GetTextReader(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TextReader? GetNullableTextReader(this SqlDataReader reader, string columnName)
            => reader.GetNullableTextReader(reader.GetOrdinal(columnName));


        // =========================================================================
        // Async large‑data helpers – KEPT because they read huge BLOBs/CLOBs
        // =========================================================================
        public static async Task<ReadOnlyMemory<byte>> GetAllBytesStreamAsync(
            this SqlDataReader reader,
            int ordinal,
            int bufferSize = 81920,
            CancellationToken cancellationToken = default)
        {

            using var stream = reader.GetStream(ordinal);
            byte[] buffer = ArrayPool<byte>.Shared.Rent(bufferSize);
            try
            {
                long streamLength = stream.CanSeek ? stream.Length : 0;
                using var ms = streamLength > 0 && streamLength <= int.MaxValue
                    ? new MemoryStream((int)streamLength)
                    : new MemoryStream();

                Memory<byte> memoryBuffer = buffer.AsMemory(0, bufferSize);

                while (true)
                {
                    int read = await stream.ReadAsync(memoryBuffer, 
                        cancellationToken).ConfigureAwait(false);
                    if (read <= 0)
                        break;
                    ms.Write(buffer.AsSpan(0, read));
                }

                if (ms.TryGetBuffer(out ArraySegment<byte> segment))
                    return new ReadOnlyMemory<byte>(segment.Array!, segment.Offset, segment.Count);

                return ms.ToArray();
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }

        }

        public static async Task<ReadOnlyMemory<byte>?> GetNullableAllBytesStreamAsync(
            this SqlDataReader reader,
            int ordinal,
            int bufferSize = 81920,
            CancellationToken cancellationToken = default)
        {
            if (reader.IsDBNull(ordinal)) 
                return null;
            return await GetAllBytesStreamAsync(reader, ordinal, bufferSize, cancellationToken).ConfigureAwait(false);
        }

        public static Task<ReadOnlyMemory<byte>> GetAllBytesStreamAsync(
            this SqlDataReader reader, string columnName,
            int bufferSize = 81920, CancellationToken cancellationToken = default)
            => GetAllBytesStreamAsync(reader, reader.GetOrdinal(columnName), bufferSize, cancellationToken);

        public static Task<ReadOnlyMemory<byte>?> GetNullableAllBytesStreamAsync(
            this SqlDataReader reader, string columnName,
            int bufferSize = 81920, CancellationToken cancellationToken = default)
            => GetNullableAllBytesStreamAsync(reader, reader.GetOrdinal(columnName), bufferSize, cancellationToken);


        // =================================================================================== //
        // =================================================================================== //
        
        public static async Task<string> GetAllTextStreamAsync(
            this SqlDataReader reader, 
            int ordinal, 
            CancellationToken cancellationToken = default)
        {
            using var textReader = reader.GetTextReader(ordinal);
            return await textReader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }

        public static async Task<string?> GetNullableAllTextStreamAsync(
            this SqlDataReader reader, int ordinal, CancellationToken cancellationToken = default)
        {
            if (reader.IsDBNull(ordinal)) 
                return null;
            using var textReader = reader.GetTextReader(ordinal);
            return await textReader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }

        public static Task<string> GetAllTextStreamAsync(
            this SqlDataReader reader, string columnName, CancellationToken cancellationToken = default)
            => GetAllTextStreamAsync(reader, reader.GetOrdinal(columnName), cancellationToken);

        public static Task<string?> GetNullableAllTextStreamAsync(
            this SqlDataReader reader, string columnName, CancellationToken cancellationToken = default)
            => GetNullableAllTextStreamAsync(reader, reader.GetOrdinal(columnName), cancellationToken);

    }

}
