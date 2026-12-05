using NpgsqlTypes;
using System.Net;
using System.Numerics;


namespace OVIAXON.Domain.Extensions.PostgreSqlExtensions.NpgsqlDataReaderExtensions
{
    /// <summary>
    /// Enterprise-grade, high-performance extension methods for <see cref="NpgsqlDataReader"/>.
    /// Mirrors the SqlServerDataReaderExtensions API surface one-for-one against
    /// NpgsqlSqlParameterExtensions: every Add&lt;Type&gt;Parameter has a matching Get&lt;Type&gt; /
    /// GetNullable&lt;Type&gt; pair here, each reachable by ordinal and by column name.
    ///
    /// Design notes (read once, applies to the whole file):
    ///
    ///  1) Plain ordinal-int overloads are intentionally OMITTED wherever they would be an exact,
    ///     same-signature duplicate of a member NpgsqlDataReader/DbDataReader already exposes
    ///     natively (e.g. GetBoolean(int), GetStream(int), GetTextReader(int)). Instance members
    ///     always win member-lookup over extension methods with an identical signature, so such
    ///     an extension would compile but could never actually be invoked — dead code. In every
    ///     one of those cases the Nullable(ordinal) / plain(name) / Nullable(name) overloads are
    ///     still provided in full, since none of those three collide with anything native.
    ///
    ///  2) A few PostgreSQL types (line, path, circle, box, cube) were given TWO parameter
    ///     overloads in the source system, one taking a strongly-typed Npgsql struct and one
    ///     taking a NetTopologySuite shape. A Get method can't be overloaded by return type alone
    ///     (only ordinal/columnName is available to distinguish overloads), so each such type gets
    ///     one canonical Get&lt;Type&gt; (the native Npgsql struct — cheapest, no plugin surprises)
    ///     plus one Get&lt;Type&gt;AsPolygon / Get&lt;Type&gt;AsLineString / Get&lt;Type&gt;AsLinearRing
    ///     alternate. Same reasoning for GetTsVector/GetTsVectorText and GetTsQuery/GetTsQueryText.
    ///
    ///  3) GetChar was deliberately renamed GetCharacter. IDataRecord already defines
    ///     "char GetChar(int)" (single character, inherited by every ADO.NET reader). Naming an
    ///     extension "string GetChar(this NpgsqlDataReader, int)" would silently be shadowed by
    ///     that native member for the ordinal overload — any code written against the *intended*
    ///     string-returning extension would fail to compile the moment it hit the ordinal call.
    ///     GetCharacter avoids the trap entirely while keeping the Postgres type name ("character")
    ///     recognizable, and gets the full 4-method treatment since nothing collides.
    ///
    ///  4) Types that require an Npgsql plugin to be registered on the NpgsqlDataSourceBuilder:
    ///       - Point / Line / LSeg / FilePath / Polygon / Circle / Box / Geometry / Geography
    ///         -> .UseNetTopologySuite()
    ///       - Hstore (Dictionary&lt;string,string&gt;) -> .UseHstore()
    ///       - Cube -> the "cube" extension must be CREATEd in the database and mapped
    ///     Reading a column of one of these types without the matching plugin throws at runtime,
    ///     not compile time — this is a PostgreSQL/Npgsql configuration concern, not a bug here.
    ///
    ///  5) No async Get* overloads exist for scalar columns: once a row is buffered, extracting a
    ///     short/int/decimal/string/etc. from it is pure in-memory work — wrapping that in a Task
    ///     only adds overhead. Real async only shows up where actual I/O can happen: draining a
    ///     large bytea/text value (GetAllBytesStreamAsync / GetAllTextStreamAsync). For those, and
    ///     for the sync GetStream/GetTextReader helpers, open the command with
    ///     CommandBehavior.SequentialAccess and read columns strictly in ordinal order — under
    ///     SequentialAccess, once you advance past a column you cannot go back to it.
    /// </summary>
    public static class NpgsqlDataReaderExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Validate(this NpgsqlDataReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);
        }

        // =========================================================================
        // ====================== INTEGERS | DOUBLES ============================
        // =========================================================================

        // -------- SmallInt (short) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short GetSmallInt(this NpgsqlDataReader reader, int ordinal)
            => reader.GetInt16(ordinal);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short? GetNullableSmallInt(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetInt16(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short GetSmallInt(this NpgsqlDataReader reader, string columnName)
            => reader.GetInt16(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short? GetNullableSmallInt(this NpgsqlDataReader reader, string columnName)
            => GetNullableSmallInt(reader, reader.GetOrdinal(columnName));

        // -------- Integer (int) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetInteger(this NpgsqlDataReader reader, int ordinal)
            => reader.GetInt32(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int? GetNullableInteger(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetInteger(this NpgsqlDataReader reader, string columnName)
            => reader.GetInt32(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int? GetNullableInteger(this NpgsqlDataReader reader, string columnName)
            => GetNullableInteger(reader, reader.GetOrdinal(columnName));

        // -------- BigInt (long) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long GetBigInt(this NpgsqlDataReader reader, int ordinal)
            => reader.GetInt64(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long? GetNullableBigInt(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetInt64(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long GetBigInt(this NpgsqlDataReader reader, string columnName)
            => reader.GetInt64(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long? GetNullableBigInt(this NpgsqlDataReader reader, string columnName)
            => GetNullableBigInt(reader, reader.GetOrdinal(columnName));

        // -------- Real (float) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float GetReal(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFloat(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float? GetNullableReal(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFloat(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float GetReal(this NpgsqlDataReader reader, string columnName)
            => reader.GetFloat(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float? GetNullableReal(this NpgsqlDataReader reader, string columnName)
            => GetNullableReal(reader, reader.GetOrdinal(columnName));

        // -------- Double precision (double) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double GetDoublePrecision(this NpgsqlDataReader reader, int ordinal)
            => reader.GetDouble(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double? GetNullableDoublePrecision(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetDouble(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double GetDoublePrecision(this NpgsqlDataReader reader, string columnName)
            => reader.GetDouble(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double? GetNullableDoublePrecision(this NpgsqlDataReader reader, string columnName)
            => GetNullableDoublePrecision(reader, reader.GetOrdinal(columnName));

        // -------- Numeric (decimal) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal GetNumeric(this NpgsqlDataReader reader, int ordinal)
            => reader.GetDecimal(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal? GetNullableNumeric(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal GetNumeric(this NpgsqlDataReader reader, string columnName)
            => reader.GetDecimal(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static decimal? GetNullableNumeric(this NpgsqlDataReader reader, string columnName)
            => GetNullableNumeric(reader, reader.GetOrdinal(columnName));

        // -------- Numeric (BigInteger) --------
        // Note: the underlying numeric value must have no fractional part, or Npgsql will throw
        // an OverflowException/InvalidCastException when materializing it as BigInteger.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BigInteger GetNumericBigInteger(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<BigInteger>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BigInteger? GetNullableNumericBigInteger(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<BigInteger>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BigInteger GetNumericBigInteger(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<BigInteger>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BigInteger? GetNullableNumericBigInteger(this NpgsqlDataReader reader, string columnName)
            => GetNullableNumericBigInteger(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ======================= BITS | BOOLEANS ==============================
        // =========================================================================

        // -------- Boolean (bool) --------
        // Plain ordinal overload omitted on purpose: NpgsqlDataReader.GetBoolean(int) already
        // exists natively with the exact same signature and return type, so an extension of the
        // same name would never be reachable. Call reader.GetBoolean(ordinal) directly for the
        // non-nullable ordinal case.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool? GetNullableBoolean(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetBoolean(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetBoolean(this NpgsqlDataReader reader, string columnName)
            => reader.GetBoolean(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool? GetNullableBoolean(this NpgsqlDataReader reader, string columnName)
            => GetNullableBoolean(reader, reader.GetOrdinal(columnName));

        // -------- Bit (BitArray) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BitArray GetBit(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<BitArray>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BitArray? GetNullableBit(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<BitArray>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BitArray GetBit(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<BitArray>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BitArray? GetNullableBit(this NpgsqlDataReader reader, string columnName)
            => GetNullableBit(reader, reader.GetOrdinal(columnName));

        // -------- Varbit (BitArray) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BitArray GetVarbit(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<BitArray>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BitArray? GetNullableVarbit(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<BitArray>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BitArray GetVarbit(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<BitArray>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BitArray? GetNullableVarbit(this NpgsqlDataReader reader, string columnName)
            => GetNullableVarbit(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ======================= TEXTS | STRINGS ==============================
        // =========================================================================

        // -------- Character (string) --------
        // Named GetCharacter, not GetChar — see design note (3) at the top of the file.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetCharacter(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableCharacter(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetCharacter(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableCharacter(this NpgsqlDataReader reader, string columnName)
            => GetNullableCharacter(reader, reader.GetOrdinal(columnName));

        // -------- Varchar (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetVarchar(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableVarchar(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetVarchar(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableVarchar(this NpgsqlDataReader reader, string columnName)
            => GetNullableVarchar(reader, reader.GetOrdinal(columnName));

        // -------- Text (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetText(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableText(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetText(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableText(this NpgsqlDataReader reader, string columnName)
            => GetNullableText(reader, reader.GetOrdinal(columnName));

        // -------- Citext (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetCitext(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableCitext(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetCitext(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableCitext(this NpgsqlDataReader reader, string columnName)
            => GetNullableCitext(reader, reader.GetOrdinal(columnName));

        // -------- Json (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetJson(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableJson(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetJson(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableJson(this NpgsqlDataReader reader, string columnName)
            => GetNullableJson(reader, reader.GetOrdinal(columnName));

        // -------- Jsonb (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetJsonb(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableJsonb(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetJsonb(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableJsonb(this NpgsqlDataReader reader, string columnName)
            => GetNullableJsonb(reader, reader.GetOrdinal(columnName));

        // -------- Xml (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetXml(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableXml(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetXml(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableXml(this NpgsqlDataReader reader, string columnName)
            => GetNullableXml(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ======================== GUIDS | UUID ================================
        // =========================================================================

        // -------- Uuid (Guid) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid GetUuid(this NpgsqlDataReader reader, int ordinal)
            => reader.GetGuid(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid? GetNullableUuid(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetGuid(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid GetUuid(this NpgsqlDataReader reader, string columnName)
            => reader.GetGuid(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid? GetNullableUuid(this NpgsqlDataReader reader, string columnName)
            => GetNullableUuid(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ======================= DATES | TIMES ================================
        // =========================================================================

        // -------- Time (TimeOnly) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TimeOnly GetTime(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<TimeOnly>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TimeOnly? GetNullableTime(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<TimeOnly>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TimeOnly GetTime(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<TimeOnly>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TimeOnly? GetNullableTime(this NpgsqlDataReader reader, string columnName)
            => GetNullableTime(reader, reader.GetOrdinal(columnName));

        // -------- TimeTz (DateTimeOffset) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset GetTimeTz(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<DateTimeOffset>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset? GetNullableTimeTz(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<DateTimeOffset>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset GetTimeTz(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset? GetNullableTimeTz(this NpgsqlDataReader reader, string columnName)
            => GetNullableTimeTz(reader, reader.GetOrdinal(columnName));

        // -------- Date (DateOnly) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateOnly GetDate(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<DateOnly>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateOnly? GetNullableDate(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<DateOnly>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateOnly GetDate(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<DateOnly>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateOnly? GetNullableDate(this NpgsqlDataReader reader, string columnName)
            => GetNullableDate(reader, reader.GetOrdinal(columnName));

        // -------- Timestamp (DateTime) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime GetTimestamp(this NpgsqlDataReader reader, int ordinal)
            => reader.GetDateTime(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime? GetNullableTimestamp(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime GetTimestamp(this NpgsqlDataReader reader, string columnName)
            => reader.GetDateTime(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime? GetNullableTimestamp(this NpgsqlDataReader reader, string columnName)
            => GetNullableTimestamp(reader, reader.GetOrdinal(columnName));

        // -------- TimestampTz (DateTimeOffset) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset GetTimestampTz(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<DateTimeOffset>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset? GetNullableTimestampTz(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<DateTimeOffset>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset GetTimestampTz(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset? GetNullableTimestampTz(this NpgsqlDataReader reader, string columnName)
            => GetNullableTimestampTz(reader, reader.GetOrdinal(columnName));

        // -------- Interval (NpgsqlInterval) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlInterval GetInterval(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlInterval>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlInterval? GetNullableInterval(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlInterval>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlInterval GetInterval(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlInterval>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlInterval? GetNullableInterval(this NpgsqlDataReader reader, string columnName)
            => GetNullableInterval(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ======================= BYTES | FILES =================================
        // =========================================================================

        // -------- Bytea (byte[]) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetBytea(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<byte[]>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableBytea(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<byte[]>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[] GetBytea(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<byte[]>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte[]? GetNullableBytea(this NpgsqlDataReader reader, string columnName)
            => GetNullableBytea(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ======================= SEARCHES | FINDS ==============================
        // =========================================================================

        // -------- Hstore (Dictionary<string,string>) — requires .UseHstore() --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Dictionary<string, string> GetHstore(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<Dictionary<string, string>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Dictionary<string, string>? GetNullableHstore(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<Dictionary<string, string>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Dictionary<string, string> GetHstore(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<Dictionary<string, string>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Dictionary<string, string>? GetNullableHstore(this NpgsqlDataReader reader, string columnName)
            => GetNullableHstore(reader, reader.GetOrdinal(columnName));

        // -------- TsVector (NpgsqlTsVector) — canonical --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlTsVector GetTsVector(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlTsVector>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlTsVector? GetNullableTsVector(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlTsVector>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlTsVector GetTsVector(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlTsVector>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlTsVector? GetNullableTsVector(this NpgsqlDataReader reader, string columnName)
            => GetNullableTsVector(reader, reader.GetOrdinal(columnName));

        // -------- TsVector as raw text --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetTsVectorText(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableTsVectorText(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetTsVectorText(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableTsVectorText(this NpgsqlDataReader reader, string columnName)
            => GetNullableTsVectorText(reader, reader.GetOrdinal(columnName));

        // -------- TsQuery (NpgsqlTsQuery) — canonical --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlTsQuery GetTsQuery(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlTsQuery>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlTsQuery? GetNullableTsQuery(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlTsQuery>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlTsQuery GetTsQuery(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlTsQuery>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlTsQuery? GetNullableTsQuery(this NpgsqlDataReader reader, string columnName)
            => GetNullableTsQuery(reader, reader.GetOrdinal(columnName));

        // -------- TsQuery as raw text --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetTsQueryText(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableTsQueryText(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetTsQueryText(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableTsQueryText(this NpgsqlDataReader reader, string columnName)
            => GetNullableTsQueryText(reader, reader.GetOrdinal(columnName));

        // -------- LTree (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetLTree(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableLTree(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetLTree(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableLTree(this NpgsqlDataReader reader, string columnName)
            => GetNullableLTree(reader, reader.GetOrdinal(columnName));

        // -------- LQuery (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetLQuery(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableLQuery(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetLQuery(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableLQuery(this NpgsqlDataReader reader, string columnName)
            => GetNullableLQuery(reader, reader.GetOrdinal(columnName));

        // -------- LTxtQuery (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetLTxtQuery(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableLTxtQuery(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetLTxtQuery(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableLTxtQuery(this NpgsqlDataReader reader, string columnName)
            => GetNullableLTxtQuery(reader, reader.GetOrdinal(columnName));

        // -------- JsonPath (string) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetJsonPath(this NpgsqlDataReader reader, int ordinal)
            => reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableJsonPath(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetJsonPath(this NpgsqlDataReader reader, string columnName)
            => reader.GetString(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string? GetNullableJsonPath(this NpgsqlDataReader reader, string columnName)
            => GetNullableJsonPath(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ==================== ADDRESSES | NETWORKS =============================
        // =========================================================================

        // -------- Inet (IPAddress) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IPAddress GetInet(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<IPAddress>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IPAddress? GetNullableInet(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<IPAddress>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IPAddress GetInet(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<IPAddress>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IPAddress? GetNullableInet(this NpgsqlDataReader reader, string columnName)
            => GetNullableInet(reader, reader.GetOrdinal(columnName));

        // -------- Cidr (IPNetwork) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IPNetwork GetCidr(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<IPNetwork>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IPNetwork? GetNullableCidr(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<IPNetwork>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IPNetwork GetCidr(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<IPNetwork>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IPNetwork? GetNullableCidr(this NpgsqlDataReader reader, string columnName)
            => GetNullableCidr(reader, reader.GetOrdinal(columnName));

        // -------- MacAddr (PhysicalAddress) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PhysicalAddress GetMacAddr(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<PhysicalAddress>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PhysicalAddress? GetNullableMacAddr(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<PhysicalAddress>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PhysicalAddress GetMacAddr(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<PhysicalAddress>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PhysicalAddress? GetNullableMacAddr(this NpgsqlDataReader reader, string columnName)
            => GetNullableMacAddr(reader, reader.GetOrdinal(columnName));

        // -------- MacAddr8 (PhysicalAddress) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PhysicalAddress GetMacAddr8(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<PhysicalAddress>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PhysicalAddress? GetNullableMacAddr8(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<PhysicalAddress>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PhysicalAddress GetMacAddr8(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<PhysicalAddress>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PhysicalAddress? GetNullableMacAddr8(this NpgsqlDataReader reader, string columnName)
            => GetNullableMacAddr8(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ==================== GEOMETRIES | GEOGRAPHIES =========================
        // ============ (require NpgsqlDataSourceBuilder.UseNetTopologySuite()) ===
        // =========================================================================

        // -------- Point (Point) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Point GetPoint(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<Point>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Point? GetNullablePoint(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<Point>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Point GetPoint(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<Point>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Point? GetNullablePoint(this NpgsqlDataReader reader, string columnName)
            => GetNullablePoint(reader, reader.GetOrdinal(columnName));

        // -------- Line (NpgsqlLine) — canonical --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlLine GetLine(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlLine>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlLine? GetNullableLine(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlLine>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlLine GetLine(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlLine>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlLine? GetNullableLine(this NpgsqlDataReader reader, string columnName)
            => GetNullableLine(reader, reader.GetOrdinal(columnName));

        // -------- Line as LineString (alternate representation) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineString GetLineAsLineString(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<LineString>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineString? GetNullableLineAsLineString(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<LineString>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineString GetLineAsLineString(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<LineString>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineString? GetNullableLineAsLineString(this NpgsqlDataReader reader, string columnName)
            => GetNullableLineAsLineString(reader, reader.GetOrdinal(columnName));

        // -------- LSeg (LineSegment) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineSegment GetLSeg(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<LineSegment>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineSegment? GetNullableLSeg(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<LineSegment>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineSegment GetLSeg(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<LineSegment>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineSegment? GetNullableLSeg(this NpgsqlDataReader reader, string columnName)
            => GetNullableLSeg(reader, reader.GetOrdinal(columnName));

        // -------- FilePath (LineString) — canonical --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineString GetPath(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<LineString>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineString? GetNullablePath(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<LineString>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineString GetPath(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<LineString>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LineString? GetNullablePath(this NpgsqlDataReader reader, string columnName)
            => GetNullablePath(reader, reader.GetOrdinal(columnName));

        // -------- FilePath as LinearRing (alternate representation, closed paths) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LinearRing GetPathAsLinearRing(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<LinearRing>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LinearRing? GetNullablePathAsLinearRing(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<LinearRing>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LinearRing GetPathAsLinearRing(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<LinearRing>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static LinearRing? GetNullablePathAsLinearRing(this NpgsqlDataReader reader, string columnName)
            => GetNullablePathAsLinearRing(reader, reader.GetOrdinal(columnName));

        // -------- Polygon (Polygon) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon GetPolygon(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<Polygon>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon? GetNullablePolygon(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<Polygon>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon GetPolygon(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<Polygon>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon? GetNullablePolygon(this NpgsqlDataReader reader, string columnName)
            => GetNullablePolygon(reader, reader.GetOrdinal(columnName));

        // -------- Circle (NpgsqlCircle) — canonical --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlCircle GetCircle(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlCircle>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlCircle? GetNullableCircle(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlCircle>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlCircle GetCircle(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlCircle>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlCircle? GetNullableCircle(this NpgsqlDataReader reader, string columnName)
            => GetNullableCircle(reader, reader.GetOrdinal(columnName));

        // -------- Circle as Polygon (alternate representation) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon GetCircleAsPolygon(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<Polygon>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon? GetNullableCircleAsPolygon(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<Polygon>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon GetCircleAsPolygon(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<Polygon>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon? GetNullableCircleAsPolygon(this NpgsqlDataReader reader, string columnName)
            => GetNullableCircleAsPolygon(reader, reader.GetOrdinal(columnName));

        // -------- Box (NpgsqlBox) — canonical --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlBox GetBox(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlBox>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlBox? GetNullableBox(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlBox>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlBox GetBox(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlBox>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlBox? GetNullableBox(this NpgsqlDataReader reader, string columnName)
            => GetNullableBox(reader, reader.GetOrdinal(columnName));

        // -------- Box as Polygon (alternate representation) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon GetBoxAsPolygon(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<Polygon>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon? GetNullableBoxAsPolygon(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<Polygon>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon GetBoxAsPolygon(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<Polygon>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon? GetNullableBoxAsPolygon(this NpgsqlDataReader reader, string columnName)
            => GetNullableBoxAsPolygon(reader, reader.GetOrdinal(columnName));

        // -------- Cube (NpgsqlCube) — canonical. Requires the "cube" extension --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlCube GetCube(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlCube>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlCube? GetNullableCube(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlCube>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlCube GetCube(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlCube>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlCube? GetNullableCube(this NpgsqlDataReader reader, string columnName)
            => GetNullableCube(reader, reader.GetOrdinal(columnName));

        // -------- Cube as Polygon (alternate representation) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon GetCubeAsPolygon(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<Polygon>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon? GetNullableCubeAsPolygon(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<Polygon>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon GetCubeAsPolygon(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<Polygon>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Polygon? GetNullableCubeAsPolygon(this NpgsqlDataReader reader, string columnName)
            => GetNullableCubeAsPolygon(reader, reader.GetOrdinal(columnName));

        // -------- Geography (Geometry) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Geometry GetGeography(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<Geometry>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Geometry? GetNullableGeography(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<Geometry>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Geometry GetGeography(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<Geometry>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Geometry? GetNullableGeography(this NpgsqlDataReader reader, string columnName)
            => GetNullableGeography(reader, reader.GetOrdinal(columnName));

        // -------- Geometry (Geometry) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Geometry GetGeometry(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<Geometry>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Geometry? GetNullableGeometry(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<Geometry>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Geometry GetGeometry(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<Geometry>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Geometry? GetNullableGeometry(this NpgsqlDataReader reader, string columnName)
            => GetNullableGeometry(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ======================= RANGES | MULTIRANGES ==========================
        // =========================================================================

        // -------- Generic Range<T> --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<T> GetRange<T>(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlRange<T>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<T>? GetNullableRange<T>(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlRange<T>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<T> GetRange<T>(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlRange<T>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<T>? GetNullableRange<T>(this NpgsqlDataReader reader, string columnName)
            => GetNullableRange<T>(reader, reader.GetOrdinal(columnName));

        // -------- Generic Multirange<T> --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<T>> GetMultirange<T>(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<List<NpgsqlRange<T>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<T>>? GetNullableMultirange<T>(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<List<NpgsqlRange<T>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<T>> GetMultirange<T>(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<List<NpgsqlRange<T>>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<T>>? GetNullableMultirange<T>(this NpgsqlDataReader reader, string columnName)
            => GetNullableMultirange<T>(reader, reader.GetOrdinal(columnName));

        // -------- IntegerRange (int4range) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<int> GetIntegerRange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlRange<int>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<int>? GetNullableIntegerRange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlRange<int>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<int> GetIntegerRange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlRange<int>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<int>? GetNullableIntegerRange(this NpgsqlDataReader reader, string columnName)
            => GetNullableIntegerRange(reader, reader.GetOrdinal(columnName));

        // -------- IntegerMultirange (int4multirange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<int>> GetIntegerMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<List<NpgsqlRange<int>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<int>>? GetNullableIntegerMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<List<NpgsqlRange<int>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<int>> GetIntegerMultirange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<List<NpgsqlRange<int>>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<int>>? GetNullableIntegerMultirange(this NpgsqlDataReader reader, string columnName)
            => GetNullableIntegerMultirange(reader, reader.GetOrdinal(columnName));

        // -------- BigIntRange (int8range) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<long> GetBigIntRange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlRange<long>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<long>? GetNullableBigIntRange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlRange<long>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<long> GetBigIntRange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlRange<long>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<long>? GetNullableBigIntRange(this NpgsqlDataReader reader, string columnName)
            => GetNullableBigIntRange(reader, reader.GetOrdinal(columnName));

        // -------- BigIntMultirange (int8multirange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<long>> GetBigIntMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<List<NpgsqlRange<long>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<long>>? GetNullableBigIntMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<List<NpgsqlRange<long>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<long>> GetBigIntMultirange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<List<NpgsqlRange<long>>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<long>>? GetNullableBigIntMultirange(this NpgsqlDataReader reader, string columnName)
            => GetNullableBigIntMultirange(reader, reader.GetOrdinal(columnName));

        // -------- NumericRange (numrange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<decimal> GetNumericRange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlRange<decimal>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<decimal>? GetNullableNumericRange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlRange<decimal>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<decimal> GetNumericRange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlRange<decimal>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<decimal>? GetNullableNumericRange(this NpgsqlDataReader reader, string columnName)
            => GetNullableNumericRange(reader, reader.GetOrdinal(columnName));

        // -------- NumericMultirange (nummultirange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<decimal>> GetNumericMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<List<NpgsqlRange<decimal>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<decimal>>? GetNullableNumericMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<List<NpgsqlRange<decimal>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<decimal>> GetNumericMultirange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<List<NpgsqlRange<decimal>>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<decimal>>? GetNullableNumericMultirange(this NpgsqlDataReader reader, string columnName)
            => GetNullableNumericMultirange(reader, reader.GetOrdinal(columnName));

        // -------- DateRange (daterange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateOnly> GetDateRange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlRange<DateOnly>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateOnly>? GetNullableDateRange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlRange<DateOnly>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateOnly> GetDateRange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlRange<DateOnly>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateOnly>? GetNullableDateRange(this NpgsqlDataReader reader, string columnName)
            => GetNullableDateRange(reader, reader.GetOrdinal(columnName));

        // -------- DateMultirange (datemultirange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateOnly>> GetDateMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<List<NpgsqlRange<DateOnly>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateOnly>>? GetNullableDateMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<List<NpgsqlRange<DateOnly>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateOnly>> GetDateMultirange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<List<NpgsqlRange<DateOnly>>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateOnly>>? GetNullableDateMultirange(this NpgsqlDataReader reader, string columnName)
            => GetNullableDateMultirange(reader, reader.GetOrdinal(columnName));

        // -------- TimestampRange (tsrange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateTime> GetTimestampRange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlRange<DateTime>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateTime>? GetNullableTimestampRange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlRange<DateTime>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateTime> GetTimestampRange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlRange<DateTime>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateTime>? GetNullableTimestampRange(this NpgsqlDataReader reader, string columnName)
            => GetNullableTimestampRange(reader, reader.GetOrdinal(columnName));

        // -------- TimestampMultirange (tsmultirange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateTime>> GetTimestampMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<List<NpgsqlRange<DateTime>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateTime>>? GetNullableTimestampMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<List<NpgsqlRange<DateTime>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateTime>> GetTimestampMultirange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<List<NpgsqlRange<DateTime>>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateTime>>? GetNullableTimestampMultirange(this NpgsqlDataReader reader, string columnName)
            => GetNullableTimestampMultirange(reader, reader.GetOrdinal(columnName));

        // -------- TimestampTzRange (tstzrange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateTimeOffset> GetTimestampTzRange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<NpgsqlRange<DateTimeOffset>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateTimeOffset>? GetNullableTimestampTzRange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<NpgsqlRange<DateTimeOffset>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateTimeOffset> GetTimestampTzRange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<NpgsqlRange<DateTimeOffset>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NpgsqlRange<DateTimeOffset>? GetNullableTimestampTzRange(this NpgsqlDataReader reader, string columnName)
            => GetNullableTimestampTzRange(reader, reader.GetOrdinal(columnName));

        // -------- TimestampTzMultirange (tstzmultirange) --------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateTimeOffset>> GetTimestampTzMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<List<NpgsqlRange<DateTimeOffset>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateTimeOffset>>? GetNullableTimestampTzMultirange(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<List<NpgsqlRange<DateTimeOffset>>>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateTimeOffset>> GetTimestampTzMultirange(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<List<NpgsqlRange<DateTimeOffset>>>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<NpgsqlRange<DateTimeOffset>>? GetNullableTimestampTzMultirange(this NpgsqlDataReader reader, string columnName)
            => GetNullableTimestampTzMultirange(reader, reader.GetOrdinal(columnName));


        // =========================================================================
        // ================= Streaming helpers (sync) — kept because they =========
        // ================= return disposables. Use with CommandBehavior. ========
        // ================= SequentialAccess + strictly ordinal-ordered reads. ===
        // =========================================================================

        // Plain GetStream(int)/GetTextReader(int) omitted on purpose — NpgsqlDataReader already
        // exposes both natively with identical signatures; see design note (1) at the top.

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Stream? GetNullableStream(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetStream(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Stream GetStream(this NpgsqlDataReader reader, string columnName)
            => reader.GetStream(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Stream? GetNullableStream(this NpgsqlDataReader reader, string columnName)
            => reader.GetNullableStream(reader.GetOrdinal(columnName));

        // Plain GetTextReader(int)/GetTextReader(string) omitted on purpose — NpgsqlDataReader already
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TextReader? GetNullableTextReader(this NpgsqlDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? null : reader.GetTextReader(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TextReader GetTextReader(this NpgsqlDataReader reader, string columnName)
            => reader.GetTextReader(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TextReader? GetNullableTextReader(this NpgsqlDataReader reader, string columnName)
            => reader.GetNullableTextReader(reader.GetOrdinal(columnName));


        // =========================================================================
        // ============== Async large-data helpers — the ONLY async methods ========
        // ============== in this file. Use CommandBehavior.SequentialAccess. ======
        // =========================================================================

        public static async Task<ReadOnlyMemory<byte>> GetAllBytesStreamAsync(
            this NpgsqlDataReader reader,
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
            this NpgsqlDataReader reader,
            int ordinal,
            int bufferSize = 81920,
            CancellationToken cancellationToken = default)
        {
            if (reader.IsDBNull(ordinal))
                return null;
            return await GetAllBytesStreamAsync(reader, ordinal, bufferSize, cancellationToken).ConfigureAwait(false);
        }

        public static Task<ReadOnlyMemory<byte>> GetAllBytesStreamAsync(
            this NpgsqlDataReader reader, string columnName,
            int bufferSize = 81920, CancellationToken cancellationToken = default)
            => GetAllBytesStreamAsync(reader, reader.GetOrdinal(columnName), bufferSize, cancellationToken);

        public static Task<ReadOnlyMemory<byte>?> GetNullableAllBytesStreamAsync(
            this NpgsqlDataReader reader, string columnName,
            int bufferSize = 81920, CancellationToken cancellationToken = default)
            => GetNullableAllBytesStreamAsync(reader, reader.GetOrdinal(columnName), bufferSize, cancellationToken);


        // =================================================================================== //
        // =================================================================================== //

        public static async Task<string> GetAllTextStreamAsync(
            this NpgsqlDataReader reader,
            int ordinal,
            CancellationToken cancellationToken = default)
        {
            using var textReader = reader.GetTextReader(ordinal);
            return await textReader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }

        public static async Task<string?> GetNullableAllTextStreamAsync(
            this NpgsqlDataReader reader, int ordinal, CancellationToken cancellationToken = default)
        {
            if (reader.IsDBNull(ordinal))
                return null;
            using var textReader = reader.GetTextReader(ordinal);
            return await textReader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }

        public static Task<string> GetAllTextStreamAsync(
            this NpgsqlDataReader reader, string columnName, CancellationToken cancellationToken = default)
            => GetAllTextStreamAsync(reader, reader.GetOrdinal(columnName), cancellationToken);

        public static Task<string?> GetNullableAllTextStreamAsync(
            this NpgsqlDataReader reader, string columnName, CancellationToken cancellationToken = default)
            => GetNullableAllTextStreamAsync(reader, reader.GetOrdinal(columnName), cancellationToken);


        // =========================================================================
        // ============ Generic fallback (composites, enums, arrays, or any ========
        // ============ type not covered above) — the Postgres analogue of the =====
        // ============ SqlServerOptions Variant/UDT escape hatch. ========================
        // =========================================================================

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetValue<T>(this NpgsqlDataReader reader, int ordinal)
            => reader.GetFieldValue<T>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableValueStruct<T>(this NpgsqlDataReader reader, int ordinal) where T : struct
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableValueClass<T>(this NpgsqlDataReader reader, int ordinal) where T : class?
            => reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetValue<T>(this NpgsqlDataReader reader, string columnName)
            => reader.GetFieldValue<T>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableValueStruct<T>(this NpgsqlDataReader reader, string columnName) where T : struct
            => reader.GetNullableValueStruct<T>(reader.GetOrdinal(columnName));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T? GetNullableValueClass<T>(this NpgsqlDataReader reader, string columnName) where T : class?
            => reader.GetNullableValueClass<T>(reader.GetOrdinal(columnName));


    }


}

