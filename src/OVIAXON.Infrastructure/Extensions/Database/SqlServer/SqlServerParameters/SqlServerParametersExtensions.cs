using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Domain.Extensions.SqlServerExtensions.SqlServerParameterExtensions
{
    public static class SqlServerParameterExtensions
    {

        private static SqlParameter AddParameterCore<TValue>(
SqlCommand command,
string name,
TValue value,
SqlDbType sqlDbType,
ParameterDirection direction,
bool isNullable = false,
int? size = null,
byte? precision = null,
byte? scale = null,
string? typeName = null,
string? udtTypeName = null,
bool forceColumnEncryption = false)
        {

            if (command is null)
                throw new ArgumentNullException(nameof(command));

            if (command.Connection is null)
                throw new InvalidOperationException("Command.Connection must be assigned before adding parameters.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Parameter name cannot be null or empty.", nameof(name));

            SqlParameter parameter = command.CreateParameter();
            parameter.ParameterName = GetParameterName(name);
            parameter.SqlDbType = sqlDbType;
            parameter.Direction = direction;
            parameter.IsNullable = isNullable;
            parameter.ForceColumnEncryption = forceColumnEncryption;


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


            if (size.HasValue)
                parameter.Size = size.Value;

            if (precision.HasValue)
                parameter.Precision = precision.Value;

            if (scale.HasValue)
                parameter.Scale = scale.Value;

            if (!string.IsNullOrWhiteSpace(typeName))
                parameter.TypeName = typeName;

            if (!string.IsNullOrWhiteSpace(udtTypeName))
                parameter.UdtTypeName = udtTypeName;

            command.Parameters.Add(parameter);
            return parameter;

        }


        private static string GetParameterName(string name)
            => "@" + name.TrimStart('@');


        // =====================================================================
        // TinyInt
        // =====================================================================

        public static SqlParameter AddTinyIntParameter(
            this SqlCommand command,
            string name,
            byte value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte>(command, name, value, SqlDbType.TinyInt,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableTinyIntParameter(
            this SqlCommand command,
            string name,
            byte? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte?>(command, name, value, SqlDbType.TinyInt,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // SmallInt
        // =====================================================================

        public static SqlParameter AddSmallIntParameter(
            this SqlCommand command,
            string name,
            short value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<short>(command, name, value, SqlDbType.SmallInt,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableSmallIntParameter(
            this SqlCommand command,
            string name,
            short? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<short?>(command, name, value, SqlDbType.SmallInt,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);


        // Convenience overload: sbyte has no native SQL Server type, so SmallInt is the safe fit.
        public static SqlParameter AddSmallIntParameter(
            this SqlCommand command,
            string name,
            sbyte value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<short>(command, name, (short)value, SqlDbType.SmallInt,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableSmallIntParameter(
            this SqlCommand command,
            string name,
            sbyte? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<short?>(command, name, (short?)value, SqlDbType.SmallInt,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // Int / BigInt
        // =====================================================================

        public static SqlParameter AddIntParameter(
            this SqlCommand command,
            string name,
            int value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<int>(command, name, value, SqlDbType.Int,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableIntParameter(
            this SqlCommand command,
            string name,
            int? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<int?>(command, name, value, SqlDbType.Int,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddBigIntParameter(
            this SqlCommand command,
            string name,
            long value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<long>(command, name, value, SqlDbType.BigInt,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableBigIntParameter(
            this SqlCommand command,
            string name,
            long? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<long?>(command, name, value, SqlDbType.BigInt,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // Bit
        // =====================================================================

        public static SqlParameter AddBitParameter(
            this SqlCommand command,
            string name,
            bool value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<bool>(command, name, value, SqlDbType.Bit,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableBitParameter(
            this SqlCommand command,
            string name,
            bool? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<bool?>(command, name, value, SqlDbType.Bit,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // Real / Float
        // =====================================================================

        public static SqlParameter AddRealParameter(
            this SqlCommand command,
            string name,
            float value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<float>(command, name, value, SqlDbType.Real,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableRealParameter(
            this SqlCommand command,
            string name,
            float? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<float?>(command, name, value, SqlDbType.Real,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddFloatParameter(
            this SqlCommand command,
            string name,
            double value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<double>(command, name, value, SqlDbType.Float,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableFloatParameter(
            this SqlCommand command,
            string name,
            double? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<double?>(command, name, value, SqlDbType.Float,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // Decimal / Money / SmallMoney
        // =====================================================================

        public static SqlParameter AddDecimalParameter(
            this SqlCommand command,
            string name,
            decimal value,
            byte? precision = null,
            byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<decimal>(command, name, value, SqlDbType.Decimal, direction, isNullable: false,
                precision: precision, scale: scale, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableDecimalParameter(
            this SqlCommand command,
            string name,
            decimal? value,
            byte? precision = null,
            byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<decimal?>(command, name, value, SqlDbType.Decimal, direction,
                isNullable: true, precision: precision, scale: scale, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddMoneyParameter(
            this SqlCommand command,
            string name,
            decimal value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<decimal>(command, name, value, SqlDbType.Money,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableMoneyParameter(
            this SqlCommand command,
            string name,
            decimal? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<decimal?>(command, name, value, SqlDbType.Money,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddSmallMoneyParameter(
            this SqlCommand command,
            string name,
            decimal value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<decimal>(command, name, value, SqlDbType.SmallMoney,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableSmallMoneyParameter(
            this SqlCommand command,
            string name,
            decimal? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<decimal?>(command, name, value, SqlDbType.SmallMoney,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // Date / Time
        // =====================================================================

        public static SqlParameter AddDateParameter(
            this SqlCommand command,
            string name,
            DateTime value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTime>(command, name, value, SqlDbType.Date,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableDateParameter(
            this SqlCommand command,
            string name,
            DateTime? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTime?>(command, name, value, SqlDbType.Date,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddTimeParameter(
            this SqlCommand command,
            string name,
            TimeSpan value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<TimeSpan>(command, name, value, SqlDbType.Time,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableTimeParameter(
            this SqlCommand command,
            string name,
            TimeSpan? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<TimeSpan?>(command, name, value, SqlDbType.Time,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddDateTimeParameter(
            this SqlCommand command,
            string name,
            DateTime value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTime>(command, name, value, SqlDbType.DateTime,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableDateTimeParameter(
            this SqlCommand command,
            string name,
            DateTime? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTime?>(command, name, value, SqlDbType.DateTime,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddDateTime2Parameter(
            this SqlCommand command,
            string name,
            DateTime value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTime>(command, name, value, SqlDbType.DateTime2,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableDateTime2Parameter(
            this SqlCommand command,
            string name,
            DateTime? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTime?>(command, name, value, SqlDbType.DateTime2,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddDateTimeOffsetParameter(
            this SqlCommand command,
            string name,
            DateTimeOffset value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTimeOffset>(command, name, value, SqlDbType.DateTimeOffset,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableDateTimeOffsetParameter(
            this SqlCommand command,
            string name,
            DateTimeOffset? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTimeOffset?>(command, name, value, SqlDbType.DateTimeOffset,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddSmallDateTimeParameter(
            this SqlCommand command,
            string name,
            DateTime value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTime>(command, name, value, SqlDbType.SmallDateTime,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableSmallDateTimeParameter(
            this SqlCommand command,
            string name,
            DateTime? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DateTime?>(command, name, value, SqlDbType.SmallDateTime,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // UniqueIdentifier
        // =====================================================================

        public static SqlParameter AddUniqueIdentifierParameter(
            this SqlCommand command,
            string name,
            Guid value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<Guid>(command, name, value, SqlDbType.UniqueIdentifier,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableUniqueIdentifierParameter(
            this SqlCommand command,
            string name,
            Guid? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<Guid?>(command, name, value, SqlDbType.UniqueIdentifier,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // Strings
        // =====================================================================

        public static SqlParameter AddCharParameter(
            this SqlCommand command,
            string name,
            string value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string>(command, name, value, SqlDbType.Char,
                direction, isNullable: false, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableCharParameter(
            this SqlCommand command,
            string name,
            string? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string?>(command, name, value, SqlDbType.Char,
                direction, isNullable: true, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddVarCharParameter(
            this SqlCommand command,
            string name,
            string value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string>(command, name, value, SqlDbType.VarChar,
                direction, isNullable: false, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableVarCharParameter(
            this SqlCommand command,
            string name,
            string? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string?>(command, name, value, SqlDbType.VarChar,
                direction, isNullable: true, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNCharParameter(
            this SqlCommand command,
            string name,
            string value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string>(command, name, value, SqlDbType.NChar,
                direction, isNullable: false, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableNCharParameter(
            this SqlCommand command,
            string name,
            string? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string?>(command, name, value, SqlDbType.NChar,
                direction, isNullable: true, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNVarCharParameter(
            this SqlCommand command,
            string name,
            string value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string>(command, name, value, SqlDbType.NVarChar,
                direction, isNullable: false, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableNVarCharParameter(
            this SqlCommand command,
            string name,
            string? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string?>(command, name, value, SqlDbType.NVarChar,
                direction, isNullable: true, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddTextParameter(
            this SqlCommand command,
            string name,
            string value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string>(command, name, value, SqlDbType.Text,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableTextParameter(
            this SqlCommand command,
            string name,
            string? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string?>(command, name, value, SqlDbType.Text,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNTextParameter(
            this SqlCommand command,
            string name,
            string value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string>(command, name, value, SqlDbType.NText,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableNTextParameter(
            this SqlCommand command,
            string name,
            string? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string?>(command, name, value, SqlDbType.NText,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // Binary
        // =====================================================================

        public static SqlParameter AddBinaryParameter(
            this SqlCommand command,
            string name,
            byte[] value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte[]>(command, name, value, SqlDbType.Binary,
                direction, isNullable: false, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableBinaryParameter(
            this SqlCommand command,
            string name,
            byte[]? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte[]?>(command, name, value, SqlDbType.Binary,
                direction, isNullable: true, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddVarBinaryParameter(
            this SqlCommand command,
            string name,
            byte[] value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte[]>(command, name, value, SqlDbType.VarBinary,
                direction, isNullable: false, size: size, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableVarBinaryParameter(
            this SqlCommand command,
            string name,
            byte[]? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte[]?>(command, name, value, SqlDbType.VarBinary,
                direction, isNullable: true, size: size, forceColumnEncryption: forceColumnEncryption);

        [Obsolete]
        public static SqlParameter AddImageParameter(
            this SqlCommand command,
            string name,
            byte[] value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte[]>(command, name, value, SqlDbType.Image,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        [Obsolete]
        public static SqlParameter AddNullableImageParameter(
            this SqlCommand command,
            string name,
            byte[]? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte[]?>(command, name, value, SqlDbType.Image,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // XML
        // =====================================================================

        public static SqlParameter AddXmlParameter(
            this SqlCommand command,
            string name,
            string xml,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string>(command, name, xml, SqlDbType.Xml,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableXmlParameter(
            this SqlCommand command,
            string name,
            string? xml,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string?>(command, name, xml, SqlDbType.Xml,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // SQL_VARIANT
        // =====================================================================

        public static SqlParameter AddVariantParameter(
            this SqlCommand command,
            string name,
            object value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<object>(command, name, value, SqlDbType.Variant,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableVariantParameter(
            this SqlCommand command,
            string name,
            object? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<object?>(command, name, value, SqlDbType.Variant,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // Structured (Table-Valued Parameter)
        // =====================================================================

        public static SqlParameter AddStructuredParameter(
            this SqlCommand command,
            string name,
            string typeName,
            DataTable value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DataTable>(command, name, value, SqlDbType.Structured,
                direction, isNullable: false, typeName: typeName, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableStructuredParameter(
            this SqlCommand command,
            string name,
            string typeName,
            DataTable? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<DataTable?>(command, name, value, SqlDbType.Structured,
                direction, isNullable: true, typeName: typeName, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // UDT
        // =====================================================================

        public static SqlParameter AddUdtParameter(
            this SqlCommand command,
            string name,
            string udtTypeName,
            object value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<object>(command, name, value, SqlDbType.Udt,
                direction, isNullable: false, udtTypeName: udtTypeName, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableUdtParameter(
            this SqlCommand command,
            string name,
            string udtTypeName,
            object? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<object?>(command, name, value, SqlDbType.Udt,
                direction, isNullable: true, udtTypeName: udtTypeName, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // RowVersion / Timestamp
        // =====================================================================

        public static SqlParameter AddRowVersionParameter(
            this SqlCommand command,
            string name,
            byte[] value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte[]>(command, name, value, SqlDbType.Timestamp,
                direction, isNullable: false, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableRowVersionParameter(
            this SqlCommand command,
            string name,
            byte[]? value,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<byte[]?>(command, name, value, SqlDbType.Timestamp,
                direction, isNullable: true, forceColumnEncryption: forceColumnEncryption);

        // =====================================================================
        // JSON compatibility helper
        // =====================================================================
        // For broad compatibility, keep JSON as NVARCHAR(MAX).
        // If your target framework exposes SqlDbType.Json, you can switch this helper to that type.
        public static SqlParameter AddJsonParameter(
            this SqlCommand command,
            string name,
            string json,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string>(command, name, json, SqlDbType.NVarChar,
                direction, isNullable: false, size: -1, forceColumnEncryption: forceColumnEncryption);

        public static SqlParameter AddNullableJsonParameter(
            this SqlCommand command,
            string name,
            string? json,
            ParameterDirection direction = ParameterDirection.Input,
            bool forceColumnEncryption = false)
            => AddParameterCore<string?>(command, name, json, SqlDbType.NVarChar,
                direction, isNullable: true, size: -1, forceColumnEncryption: forceColumnEncryption);


    }

}
