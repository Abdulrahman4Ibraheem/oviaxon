using NpgsqlTypes;
using System.Net;
using System.Numerics;

namespace OVIAXON.Domain.Extensions.PostgreSqlExtensions.NpgsqlSqlParameterExtensions
{

    public static class NpgsqlSqlParameterExtensions
    {
        private static NpgsqlParameter AddParameterCore<T>(
            this NpgsqlCommand command,
            string name,
            T value,
            NpgsqlDbType npgsqlDbType,
            string? dataTypeName = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool isNullable = false,
            int? size = null,
            byte? precision = null,
            byte? scale = null)
        {
            if (command is null)
                throw new ArgumentNullException(nameof(command));

            if (command.Connection is null)
                throw new InvalidOperationException("Command.Connection must be assigned before adding parameters.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Parameter name cannot be null or empty.", nameof(name));


            NpgsqlParameter parameter = command.CreateParameter();
            parameter.ParameterName = GetParameterName(name);
            parameter.NpgsqlDbType = npgsqlDbType;
            parameter.Direction = direction;
            parameter.IsNullable = isNullable;


            if (value is null)
            {
                if (!isNullable)
                    throw new ArgumentNullException(nameof(value),
                        $"Parameter '{name}' is non-nullable but received null.");

                parameter.Value = DBNull.Value;
            }
            else
            {
                parameter.Value = value;
            }

            if (!string.IsNullOrWhiteSpace(dataTypeName))
                parameter.DataTypeName = dataTypeName;

            if (size.HasValue)
                parameter.Size = size.Value;

            if (precision.HasValue)
                parameter.Precision = precision.Value;

            if (scale.HasValue)
                parameter.Scale = scale.Value;

            command.Parameters.Add(parameter);
            return parameter;
        }


        public static string GetParameterName(string name)
            => "@" + name.TrimStart('@', ':', '$');




        // =======================================================================
        // ====================== INTEGERS | DOUBLES ============================
        // =======================================================================

        // -------- byte (SmallInt) --------
        public static NpgsqlParameter AddSmallIntParameter(
            this NpgsqlCommand command, string name, byte value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Smallint,
                "smallint", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableSmallIntParameter(
            this NpgsqlCommand command, string name, byte? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Smallint,
                "smallint", isNullable: true, direction: direction);

        // -------- sbyte (SmallInt) --------
        public static NpgsqlParameter AddSmallIntParameter(
            this NpgsqlCommand command, string name, sbyte value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, (short)value, NpgsqlDbType.Smallint,
                "smallint", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableSmallIntParameter(
            this NpgsqlCommand command, string name, sbyte? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, (short?)value, NpgsqlDbType.Smallint,
                "smallint", isNullable: true, direction: direction);

        // -------- short (SmallInt) --------
        public static NpgsqlParameter AddSmallIntParameter(
            this NpgsqlCommand command, string name, short value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Smallint,
                "smallint", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableSmallIntParameter(
            this NpgsqlCommand command, string name, short? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Smallint,
                "smallint", isNullable: true, direction: direction);

        // -------- int (Integer) --------
        public static NpgsqlParameter AddIntegerParameter(
            this NpgsqlCommand command, string name, int value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Integer,
                "integer", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableIntegerParameter(
            this NpgsqlCommand command, string name, int? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Integer,
                "integer", isNullable: true, direction: direction);

        // -------- long (BigInt) --------
        public static NpgsqlParameter AddBigIntParameter(
            this NpgsqlCommand command, string name, long value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Bigint,
                "bigint", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableBigIntParameter(
            this NpgsqlCommand command, string name, long? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Bigint,
                "bigint", isNullable: true, direction: direction);

        // -------- float (Real) --------
        public static NpgsqlParameter AddRealParameter(
            this NpgsqlCommand command, string name, float value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Real,
                "real", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableRealParameter(
            this NpgsqlCommand command, string name, float? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Real,
                "real", isNullable: true, direction: direction);

        // -------- double (Double precision) --------
        public static NpgsqlParameter AddDoublePrecisionParameter(
            this NpgsqlCommand command, string name, double value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Double,
                "double precision", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableDoublePrecisionParameter(
            this NpgsqlCommand command, string name, double? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Double,
                "double precision", isNullable: true, direction: direction);

        // -------- decimal (Numeric) --------
        public static NpgsqlParameter AddNumericParameter(
            this NpgsqlCommand command, string name, decimal value,
            byte? precision = null, byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Numeric,
                "numeric", isNullable: false, direction: direction,
                precision: precision, scale: scale);

        public static NpgsqlParameter AddNullableNumericParameter(
            this NpgsqlCommand command, string name, decimal? value,
            byte? precision = null, byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Numeric,
                "numeric", isNullable: true, direction: direction,
                precision: precision, scale: scale);

        // -------- BigInteger (Numeric) --------
        public static NpgsqlParameter AddNumericParameter(
            this NpgsqlCommand command, string name, BigInteger value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Numeric,
                "numeric", isNullable: false, direction: direction, size: size);

        public static NpgsqlParameter AddNullableNumericParameter(
            this NpgsqlCommand command, string name, BigInteger? value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Numeric,
                "numeric", isNullable: true, direction: direction, size: size);

        // =======================================================================
        // ======================= BITS | BOOLEANS ==============================
        // =======================================================================

        // -------- bool (Boolean) --------
        public static NpgsqlParameter AddBooleanParameter(
            this NpgsqlCommand command, string name, bool value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Boolean,
                "boolean", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableBooleanParameter(
            this NpgsqlCommand command, string name, bool? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Boolean,
                "boolean", isNullable: true, direction: direction);

        // -------- BitArray (Bit) --------
        public static NpgsqlParameter AddBitParameter(
            this NpgsqlCommand command, string name, BitArray value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Bit,
                "bit", isNullable: false, direction: direction, size: size);

        public static NpgsqlParameter AddNullableBitParameter(
            this NpgsqlCommand command, string name, BitArray? value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Bit,
                "bit", isNullable: true, direction: direction, size: size);

        // -------- BitArray (Varbit) --------
        public static NpgsqlParameter AddVarbitParameter(
            this NpgsqlCommand command, string name, BitArray value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Varbit,
                "varbit", isNullable: false, direction: direction, size: size);

        public static NpgsqlParameter AddNullableVarbitParameter(
            this NpgsqlCommand command, string name, BitArray? value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Varbit,
                "varbit", isNullable: true, direction: direction, size: size);

        // =======================================================================
        // ======================= TEXTS | STRINGS ==============================
        // =======================================================================

        // -------- string (Character) --------
        public static NpgsqlParameter AddCharParameter(
            this NpgsqlCommand command, string name, string value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Char,
                "character", isNullable: false, direction: direction, size: size);

        public static NpgsqlParameter AddNullableCharParameter(
            this NpgsqlCommand command, string name, string? value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Char,
                "character", isNullable: true, direction: direction, size: size);

        // -------- string (Varchar) --------
        public static NpgsqlParameter AddVarcharParameter(
            this NpgsqlCommand command, string name, string value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Varchar,
                "character varying", isNullable: false, direction: direction, size: size);

        public static NpgsqlParameter AddNullableVarcharParameter(
            this NpgsqlCommand command, string name, string? value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Varchar,
                "character varying", isNullable: true, direction: direction, size: size);

        // -------- string (Text) --------
        public static NpgsqlParameter AddTextParameter(
            this NpgsqlCommand command, string name, string value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Text,
                "text", isNullable: false, direction: direction, size: -1);

        public static NpgsqlParameter AddNullableTextParameter(
            this NpgsqlCommand command, string name, string? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Text,
                "text", isNullable: true, direction: direction, size: -1);

        // -------- string (Citext) --------
        public static NpgsqlParameter AddCitextParameter(
            this NpgsqlCommand command, string name, string value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Citext,
                "citext", isNullable: false, direction: direction, size: -1);

        public static NpgsqlParameter AddNullableCitextParameter(
            this NpgsqlCommand command, string name, string? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Citext,
                "citext", isNullable: true, direction: direction, size: -1);

        // -------- string (Json) --------
        public static NpgsqlParameter AddJsonParameter(
            this NpgsqlCommand command, string name, string value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Json,
                "json", isNullable: false, direction: direction, size: size);

        public static NpgsqlParameter AddNullableJsonParameter(
            this NpgsqlCommand command, string name, string? value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Json,
                "json", isNullable: true, direction: direction, size: size);

        // -------- string (Jsonb) --------
        public static NpgsqlParameter AddJsonbParameter(
            this NpgsqlCommand command, string name, string value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Jsonb,
                "jsonb", isNullable: false, direction: direction, size: size);

        public static NpgsqlParameter AddNullableJsonbParameter(
            this NpgsqlCommand command, string name, string? value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Jsonb,
                "jsonb", isNullable: true, direction: direction, size: size);

        // -------- string (Xml) --------
        public static NpgsqlParameter AddXmlParameter(
            this NpgsqlCommand command, string name, string value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Xml,
                "xml", isNullable: false, direction: direction, size: size);

        public static NpgsqlParameter AddNullableXmlParameter(
            this NpgsqlCommand command, string name, string? value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Xml,
                "xml", isNullable: true, direction: direction, size: size);

        // =======================================================================
        // ======================== GUIDS | UUID ================================
        // =======================================================================

        public static NpgsqlParameter AddUuidParameter(
            this NpgsqlCommand command, string name, Guid value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Uuid,
                "uuid", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableUuidParameter(
            this NpgsqlCommand command, string name, Guid? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Uuid,
                "uuid", isNullable: true, direction: direction);

        // =======================================================================
        // ======================= DATES | TIMES ================================
        // =======================================================================

        // -------- TimeOnly (Time) --------
        public static NpgsqlParameter AddTimeParameter(
            this NpgsqlCommand command, string name, TimeOnly value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Time,
                "time", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTimeParameter(
            this NpgsqlCommand command, string name, TimeOnly? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Time,
                "time", isNullable: true, direction: direction);

        // -------- DateTimeOffset (TimeTz) --------
        public static NpgsqlParameter AddTimeTzParameter(
            this NpgsqlCommand command, string name, DateTimeOffset value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimeTz,
                "timetz", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTimeTzParameter(
            this NpgsqlCommand command, string name, DateTimeOffset? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimeTz,
                "timetz", isNullable: true, direction: direction);

        // -------- DateOnly (Date) --------
        public static NpgsqlParameter AddDateParameter(
            this NpgsqlCommand command, string name, DateOnly value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Date,
                "date", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableDateParameter(
            this NpgsqlCommand command, string name, DateOnly? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Date,
                "date", isNullable: true, direction: direction);

        // -------- DateTime (Timestamp) --------
        public static NpgsqlParameter AddTimestampParameter(
            this NpgsqlCommand command, string name, DateTime value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Timestamp,
                "timestamp", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTimestampParameter(
            this NpgsqlCommand command, string name, DateTime? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Timestamp,
                "timestamp", isNullable: true, direction: direction);

        // -------- DateTimeOffset (TimestampTz) --------
        public static NpgsqlParameter AddTimestampTzParameter(
            this NpgsqlCommand command, string name, DateTimeOffset value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampTz,
                "timestamptz", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTimestampTzParameter(
            this NpgsqlCommand command, string name, DateTimeOffset? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampTz,
                "timestamptz", isNullable: true, direction: direction);

        // -------- NpgsqlInterval (Interval) --------
        public static NpgsqlParameter AddIntervalParameter(
            this NpgsqlCommand command, string name, NpgsqlInterval value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Interval,
                "interval", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableIntervalParameter(
            this NpgsqlCommand command, string name, NpgsqlInterval? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Interval,
                "interval", isNullable: true, direction: direction);

        // =======================================================================
        // ======================= BYTES | FILES ================================
        // =======================================================================

        public static NpgsqlParameter AddByteaParameter(
            this NpgsqlCommand command, string name, byte[] value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Bytea,
                "bytea", isNullable: false, direction: direction, size: size);

        public static NpgsqlParameter AddNullableByteaParameter(
            this NpgsqlCommand command, string name, byte[]? value,
            int? size = null, ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Bytea,
                "bytea", isNullable: true, direction: direction, size: size);

        // =======================================================================
        // ======================= SEARCHES | FINDS =============================
        // =======================================================================

        // -------- Dictionary<string,string> (Hstore) --------
        public static NpgsqlParameter AddHstoreParameter(
            this NpgsqlCommand command, string name, Dictionary<string, string> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Hstore,
                "hstore", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableHstoreParameter(
            this NpgsqlCommand command, string name, Dictionary<string, string>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Hstore,
                "hstore", isNullable: true, direction: direction);

        // -------- NpgsqlTsVector (TsVector) --------
        public static NpgsqlParameter AddTsVectorParameter(
            this NpgsqlCommand command, string name, NpgsqlTsVector value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TsVector,
                "tsvector", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTsVectorParameter(
            this NpgsqlCommand command, string name, NpgsqlTsVector? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TsVector,
                "tsvector", isNullable: true, direction: direction);

        // -------- string (TsVector) --------
        public static NpgsqlParameter AddTsVectorParameter(
            this NpgsqlCommand command, string name, string value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TsVector,
                "tsvector", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTsVectorParameter(
            this NpgsqlCommand command, string name, string? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TsVector,
                "tsvector", isNullable: true, direction: direction);

        // -------- NpgsqlTsQuery (TsQuery) --------
        public static NpgsqlParameter AddTsQueryParameter(
            this NpgsqlCommand command, string name, NpgsqlTsQuery value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TsQuery,
                "tsquery", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTsQueryParameter(
            this NpgsqlCommand command, string name, NpgsqlTsQuery? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TsQuery,
                "tsquery", isNullable: true, direction: direction);

        // -------- string (TsQuery) --------
        public static NpgsqlParameter AddTsQueryParameter(
            this NpgsqlCommand command, string name, string value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TsQuery,
                "tsquery", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTsQueryParameter(
            this NpgsqlCommand command, string name, string? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TsQuery,
                "tsquery", isNullable: true, direction: direction);

        // -------- string (LTree) --------
        public static NpgsqlParameter AddLTreeParameter(
            this NpgsqlCommand command, string name, string value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.LTree,
                "ltree", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableLTreeParameter(
            this NpgsqlCommand command, string name, string? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.LTree,
                "ltree", isNullable: true, direction: direction);

        // -------- string (LQuery) --------
        public static NpgsqlParameter AddLQueryParameter(
            this NpgsqlCommand command, string name, string value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.LQuery,
                "lquery", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableLQueryParameter(
            this NpgsqlCommand command, string name, string? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.LQuery,
                "lquery", isNullable: true, direction: direction);

        // -------- string (LTxtQuery) --------
        public static NpgsqlParameter AddLTxtQueryParameter(
            this NpgsqlCommand command, string name, string value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.LTxtQuery,
                "ltxtquery", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableLTxtQueryParameter(
            this NpgsqlCommand command, string name, string? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.LTxtQuery,
                "ltxtquery", isNullable: true, direction: direction);

        // -------- string (JsonPath) --------
        public static NpgsqlParameter AddJsonPathParameter(
            this NpgsqlCommand command, string name, string value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.JsonPath,
                "jsonpath", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableJsonPathParameter(
            this NpgsqlCommand command, string name, string? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.JsonPath,
                "jsonpath", isNullable: true, direction: direction);

        // =======================================================================
        // ==================== ADDRESSES | NETWORKS ============================
        // =======================================================================

        // -------- IPAddress (Inet) --------
        public static NpgsqlParameter AddInetParameter(
            this NpgsqlCommand command, string name, IPAddress value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Inet,
                "inet", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableInetParameter(
            this NpgsqlCommand command, string name, IPAddress? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Inet,
                "inet", isNullable: true, direction: direction);

        // -------- IPNetwork (Cidr) --------
        public static NpgsqlParameter AddCidrParameter(
            this NpgsqlCommand command, string name, IPNetwork value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Cidr,
                "cidr", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableCidrParameter(
            this NpgsqlCommand command, string name, IPNetwork? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Cidr,
                "cidr", isNullable: true, direction: direction);

        // -------- PhysicalAddress (MacAddr) --------
        public static NpgsqlParameter AddMacAddrParameter(
            this NpgsqlCommand command, string name, PhysicalAddress value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.MacAddr,
                "macaddr", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableMacAddrParameter(
            this NpgsqlCommand command, string name, PhysicalAddress? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.MacAddr,
                "macaddr", isNullable: true, direction: direction);

        // -------- PhysicalAddress (MacAddr8) --------
        public static NpgsqlParameter AddMacAddr8Parameter(
            this NpgsqlCommand command, string name, PhysicalAddress value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.MacAddr8,
                "macaddr8", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableMacAddr8Parameter(
            this NpgsqlCommand command, string name, PhysicalAddress? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.MacAddr8,
                "macaddr8", isNullable: true, direction: direction);

        // =======================================================================
        // ==================== GEOMETRIES | GEOGRAPHIES ========================
        // =======================================================================

        // -------- Point (Point) --------
        public static NpgsqlParameter AddPointParameter(
            this NpgsqlCommand command, string name, Point value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Point,
                "point", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullablePointParameter(
            this NpgsqlCommand command, string name, Point? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Point,
                "point", isNullable: true, direction: direction);

        // -------- LineString (Line) --------
        public static NpgsqlParameter AddLineParameter(
            this NpgsqlCommand command, string name, LineString value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Line,
                "line", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableLineParameter(
            this NpgsqlCommand command, string name, LineString? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Line,
                "line", isNullable: true, direction: direction);

        // -------- NpgsqlLine (Line) --------
        public static NpgsqlParameter AddLineParameter(
            this NpgsqlCommand command, string name, NpgsqlLine value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Line,
                "line", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableLineParameter(
            this NpgsqlCommand command, string name, NpgsqlLine? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Line,
                "line", isNullable: true, direction: direction);

        // -------- LineSegment (LSeg) --------
        public static NpgsqlParameter AddLSegParameter(
            this NpgsqlCommand command, string name, LineSegment value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.LSeg,
                "lseg", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableLSegParameter(
            this NpgsqlCommand command, string name, LineSegment? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.LSeg,
                "lseg", isNullable: true, direction: direction);

        // -------- LineString (FilePath) --------
        public static NpgsqlParameter AddPathParameter(
            this NpgsqlCommand command, string name, LineString value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Path,
                "path", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullablePathParameter(
            this NpgsqlCommand command, string name, LineString? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Path,
                "path", isNullable: true, direction: direction);

        // -------- LinearRing (FilePath) --------
        public static NpgsqlParameter AddPathParameter(
            this NpgsqlCommand command, string name, LinearRing value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Path,
                "path", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullablePathParameter(
            this NpgsqlCommand command, string name, LinearRing? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Path,
                "path", isNullable: true, direction: direction);

        // -------- Polygon (Polygon) --------
        public static NpgsqlParameter AddPolygonParameter(
            this NpgsqlCommand command, string name, Polygon value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Polygon,
                "polygon", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullablePolygonParameter(
            this NpgsqlCommand command, string name, Polygon? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Polygon,
                "polygon", isNullable: true, direction: direction);

        // -------- Polygon (Circle) --------
        public static NpgsqlParameter AddCircleParameter(
            this NpgsqlCommand command, string name, Polygon value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Circle,
                "circle", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableCircleParameter(
            this NpgsqlCommand command, string name, Polygon? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Circle,
                "circle", isNullable: true, direction: direction);

        // -------- NpgsqlCircle (Circle) --------
        public static NpgsqlParameter AddCircleParameter(
            this NpgsqlCommand command, string name, NpgsqlCircle value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Circle,
                "circle", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableCircleParameter(
            this NpgsqlCommand command, string name, NpgsqlCircle? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Circle,
                "circle", isNullable: true, direction: direction);

        // -------- Polygon (Box) --------
        public static NpgsqlParameter AddBoxParameter(
            this NpgsqlCommand command, string name, Polygon value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Box,
                "box", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableBoxParameter(
            this NpgsqlCommand command, string name, Polygon? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Box,
                "box", isNullable: true, direction: direction);

        // -------- NpgsqlBox (Box) --------
        public static NpgsqlParameter AddBoxParameter(
            this NpgsqlCommand command, string name, NpgsqlBox value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Box,
                "box", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableBoxParameter(
            this NpgsqlCommand command, string name, NpgsqlBox? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Box,
                "box", isNullable: true, direction: direction);

        // -------- Polygon (Cube) --------
        public static NpgsqlParameter AddCubeParameter(
            this NpgsqlCommand command, string name, Polygon value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Cube,
                "cube", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableCubeParameter(
            this NpgsqlCommand command, string name, Polygon? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Cube,
                "cube", isNullable: true, direction: direction);

        // -------- NpgsqlCube (Cube) --------
        public static NpgsqlParameter AddCubeParameter(
            this NpgsqlCommand command, string name, NpgsqlCube value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Cube,
                "cube", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableCubeParameter(
            this NpgsqlCommand command, string name, NpgsqlCube? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Cube,
                "cube", isNullable: true, direction: direction);

        // -------- Geometry (Geography) --------
        public static NpgsqlParameter AddGeographyParameter(
            this NpgsqlCommand command, string name, Geometry value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Geography,
                "geography", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableGeographyParameter(
            this NpgsqlCommand command, string name, Geometry? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Geography,
                "geography", isNullable: true, direction: direction);

        // -------- Geometry (Geometry) --------
        public static NpgsqlParameter AddGeometryParameter(
            this NpgsqlCommand command, string name, Geometry value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Geometry,
                "geometry", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableGeometryParameter(
            this NpgsqlCommand command, string name, Geometry? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Geometry,
                "geometry", isNullable: true, direction: direction);

        // =======================================================================
        // ======================= RANGES | MULTIRANGES =========================
        // =======================================================================

        // -------- Generic Range --------
        public static NpgsqlParameter AddRangeParameter<TValue>(
            this NpgsqlCommand command, string name, NpgsqlRange<TValue> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Range,
                "range", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableRangeParameter<TValue>(
            this NpgsqlCommand command, string name, NpgsqlRange<TValue>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Range,
                "range", isNullable: true, direction: direction);

        // -------- Generic Multirange --------
        public static NpgsqlParameter AddMultirangeParameter<TValue>(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<TValue>> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Multirange,
                "multirange", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableMultirangeParameter<TValue>(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<TValue>>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.Multirange,
                "multirange", isNullable: true, direction: direction);

        // -------- IntegerRange (int4range) --------
        public static NpgsqlParameter AddIntegerRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<int> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.IntegerRange,
                "int4range", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableIntegerRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<int>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.IntegerRange,
                "int4range", isNullable: true, direction: direction);

        // -------- IntegerMultirange (int4multirange) --------
        public static NpgsqlParameter AddIntegerMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<int>> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.IntegerMultirange,
                "int4multirange", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableIntegerMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<int>>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.IntegerMultirange,
                "int4multirange", isNullable: true, direction: direction);

        // -------- BigIntRange (int8range) --------
        public static NpgsqlParameter AddBigIntRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<long> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.BigIntRange,
                "int8range", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableBigIntRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<long>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.BigIntRange,
                "int8range", isNullable: true, direction: direction);

        // -------- BigIntMultirange (int8multirange) --------
        public static NpgsqlParameter AddBigIntMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<long>> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.BigIntMultirange,
                "int8multirange", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableBigIntMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<long>>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.BigIntMultirange,
                "int8multirange", isNullable: true, direction: direction);

        // -------- NumericRange (numrange) --------
        public static NpgsqlParameter AddNumericRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<decimal> value,
            byte? precision = null, byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.NumericRange,
                "numrange", isNullable: false, direction: direction,
                precision: precision, scale: scale);

        public static NpgsqlParameter AddNullableNumericRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<decimal>? value,
            byte? precision = null, byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.NumericRange,
                "numrange", isNullable: true, direction: direction,
                precision: precision, scale: scale);

        // -------- NumericMultirange (nummultirange) --------
        public static NpgsqlParameter AddNumericMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<decimal>> value,
            byte? precision = null, byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.NumericMultirange,
                "nummultirange", isNullable: false, direction: direction,
                precision: precision, scale: scale);

        public static NpgsqlParameter AddNullableNumericMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<decimal>>? value,
            byte? precision = null, byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.NumericMultirange,
                "nummultirange", isNullable: true, direction: direction,
                precision: precision, scale: scale);

        // -------- DateRange (daterange) --------
        public static NpgsqlParameter AddDateRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<DateOnly> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.DateRange,
                "daterange", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableDateRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<DateOnly>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.DateRange,
                "daterange", isNullable: true, direction: direction);

        // -------- DateMultirange (datemultirange) --------
        public static NpgsqlParameter AddDateMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<DateOnly>> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.DateMultirange,
                "datemultirange", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableDateMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<DateOnly>>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.DateMultirange,
                "datemultirange", isNullable: true, direction: direction);

        // -------- TimestampRange (tsrange) --------
        public static NpgsqlParameter AddTimestampRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<DateTime> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampRange,
                "tsrange", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTimestampRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<DateTime>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampRange,
                "tsrange", isNullable: true, direction: direction);

        // -------- TimestampMultirange (tsmultirange) --------
        public static NpgsqlParameter AddTimestampMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<DateTime>> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampMultirange,
                "tsmultirange", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTimestampMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<DateTime>>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampMultirange,
                "tsmultirange", isNullable: true, direction: direction);

        // -------- TimestampTzRange (tstzrange) --------
        public static NpgsqlParameter AddTimestampTzRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<DateTimeOffset> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampTzRange,
                "tstzrange", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTimestampTzRangeParameter(
            this NpgsqlCommand command, string name, NpgsqlRange<DateTimeOffset>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampTzRange,
                "tstzrange", isNullable: true, direction: direction);

        // -------- TimestampTzMultirange (tstzmultirange) --------
        public static NpgsqlParameter AddTimestampTzMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<DateTimeOffset>> value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampTzMultirange,
                "tstzmultirange", isNullable: false, direction: direction);

        public static NpgsqlParameter AddNullableTimestampTzMultirangeParameter(
            this NpgsqlCommand command, string name, IList<NpgsqlRange<DateTimeOffset>>? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore(command, name, value, NpgsqlDbType.TimestampTzMultirange,
                "tstzmultirange", isNullable: true, direction: direction);

    }

}
