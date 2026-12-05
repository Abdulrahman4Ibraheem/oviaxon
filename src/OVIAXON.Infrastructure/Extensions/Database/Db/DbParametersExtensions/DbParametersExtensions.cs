using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Domain.Extensions.DbExtensions.DbParameterExtensions
{

    public static class DbParameterExtensions
    {

        private static DbParameter AddParameterCore<TValue>(
            DbCommand command,
            string name,
            TValue value,
            DbType dbType,
            ParameterDirection direction,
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

            DbParameter parameter = command.CreateParameter();
            parameter.ParameterName = DbDialectResolver.GetDialect(command.Connection)
                .GetParameterName(name);
            parameter.DbType = dbType;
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


            if (size.HasValue)
                parameter.Size = size.Value;

            if (precision.HasValue)
                parameter.Precision = precision.Value;

            if (scale.HasValue)
                parameter.Scale = scale.Value;

            command.Parameters.Add(parameter);
            return parameter;

        }


        // =====================================================================
        // AnsiString (DbType.AnsiString)
        // =====================================================================
        public static DbParameter AddAnsiStringParameter(
            this DbCommand command,
            string name,
            string value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string>(command, name, value, DbType.AnsiString,
                direction, isNullable: false, size: size);

        public static DbParameter AddNullableAnsiStringParameter(
            this DbCommand command,
            string name,
            string? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string?>(command, name, value, DbType.AnsiString,
                direction, isNullable: true, size: size);

        // =====================================================================
        // AnsiStringFixedLength (DbType.AnsiStringFixedLength)
        // =====================================================================
        public static DbParameter AddAnsiStringFixedLengthParameter(
            this DbCommand command,
            string name,
            string value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string>(command, name, value, DbType.AnsiStringFixedLength,
                direction, isNullable: false, size: size);

        public static DbParameter AddNullableAnsiStringFixedLengthParameter(
            this DbCommand command,
            string name,
            string? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string?>(command, name, value, DbType.AnsiStringFixedLength,
                direction, isNullable: true, size: size);

        // =====================================================================
        // Binary (DbType.Binary)
        // =====================================================================
        public static DbParameter AddBinaryParameter(
            this DbCommand command,
            string name,
            byte[] value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<byte[]>(command, name, value, DbType.Binary,
                direction, isNullable: false, size: size);

        public static DbParameter AddNullableBinaryParameter(
            this DbCommand command,
            string name,
            byte[]? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<byte[]?>(command, name, value, DbType.Binary,
                direction, isNullable: true, size: size);

        // =====================================================================
        // Boolean (DbType.Boolean)
        // =====================================================================
        public static DbParameter AddBooleanParameter(
            this DbCommand command,
            string name,
            bool value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<bool>(command, name, value, DbType.Boolean,
                direction, isNullable: false);

        public static DbParameter AddNullableBooleanParameter(
            this DbCommand command,
            string name,
            bool? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<bool?>(command, name, value, DbType.Boolean,
                direction, isNullable: true);

        // =====================================================================
        // Byte (DbType.Byte)
        // =====================================================================
        public static DbParameter AddByteParameter(
            this DbCommand command,
            string name,
            byte value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<byte>(command, name, value, DbType.Byte,
                direction, isNullable: false);

        public static DbParameter AddNullableByteParameter(
            this DbCommand command,
            string name,
            byte? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<byte?>(command, name, value, DbType.Byte,
                direction, isNullable: true);

        // =====================================================================
        // Currency (DbType.Currency)
        // =====================================================================
        public static DbParameter AddCurrencyParameter(
            this DbCommand command,
            string name,
            decimal value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<decimal>(command, name, value, DbType.Currency,
                direction, isNullable: false);

        public static DbParameter AddNullableCurrencyParameter(
            this DbCommand command,
            string name,
            decimal? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<decimal?>(command, name, value, DbType.Currency,
                direction, isNullable: true);

        // =====================================================================
        // Date (DbType.Date)
        // =====================================================================
        public static DbParameter AddDateParameter(
            this DbCommand command,
            string name,
            DateTime value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<DateTime>(command, name, value, DbType.Date,
                direction, isNullable: false);

        public static DbParameter AddNullableDateParameter(
            this DbCommand command,
            string name,
            DateTime? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<DateTime?>(command, name, value, DbType.Date,
                direction, isNullable: true);

        // =====================================================================
        // DateTime (DbType.DateTime)
        // =====================================================================
        public static DbParameter AddDateTimeParameter(
            this DbCommand command,
            string name,
            DateTime value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<DateTime>(command, name, value, DbType.DateTime,
                direction, isNullable: false);

        public static DbParameter AddNullableDateTimeParameter(
            this DbCommand command,
            string name,
            DateTime? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<DateTime?>(command, name, value, DbType.DateTime,
                direction, isNullable: true);

        // =====================================================================
        // DateTime2 (DbType.DateTime2)
        // =====================================================================
        public static DbParameter AddDateTime2Parameter(
            this DbCommand command,
            string name,
            DateTime value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<DateTime>(command, name, value, DbType.DateTime2,
                direction, isNullable: false);

        public static DbParameter AddNullableDateTime2Parameter(
            this DbCommand command,
            string name,
            DateTime? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<DateTime?>(command, name, value, DbType.DateTime2,
                direction, isNullable: true);

        // =====================================================================
        // DateTimeOffset (DbType.DateTimeOffset)
        // =====================================================================
        public static DbParameter AddDateTimeOffsetParameter(
            this DbCommand command,
            string name,
            DateTimeOffset value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<DateTimeOffset>(command, name, value, DbType.DateTimeOffset,
                direction, isNullable: false);

        public static DbParameter AddNullableDateTimeOffsetParameter(
            this DbCommand command,
            string name,
            DateTimeOffset? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<DateTimeOffset?>(command, name, value, DbType.DateTimeOffset,
                direction, isNullable: true);

        // =====================================================================
        // Decimal (DbType.Decimal) with precision/scale
        // =====================================================================
        public static DbParameter AddDecimalParameter(
            this DbCommand command,
            string name,
            decimal value,
            byte? precision = null,
            byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<decimal>(command, name, value, DbType.Decimal,
                direction, isNullable: false, precision: precision, scale: scale);

        public static DbParameter AddNullableDecimalParameter(
            this DbCommand command,
            string name,
            decimal? value,
            byte? precision = null,
            byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<decimal?>(command, name, value, DbType.Decimal,
                direction, isNullable: true, precision: precision, scale: scale);

        // =====================================================================
        // Double (DbType.Double)
        // =====================================================================
        public static DbParameter AddDoubleParameter(
            this DbCommand command,
            string name,
            double value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<double>(command, name, value, DbType.Double,
                direction, isNullable: false);

        public static DbParameter AddNullableDoubleParameter(
            this DbCommand command,
            string name,
            double? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<double?>(command, name, value, DbType.Double,
                direction, isNullable: true);

        // =====================================================================
        // Guid (DbType.Guid)
        // =====================================================================
        public static DbParameter AddGuidParameter(
            this DbCommand command,
            string name,
            Guid value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<Guid>(command, name, value, DbType.Guid,
                direction, isNullable: false);

        public static DbParameter AddNullableGuidParameter(
            this DbCommand command,
            string name,
            Guid? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<Guid?>(command, name, value, DbType.Guid,
                direction, isNullable: true);

        // =====================================================================
        // Int16 (DbType.Int16)
        // =====================================================================
        public static DbParameter AddInt16Parameter(
            this DbCommand command,
            string name,
            short value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<short>(command, name, value, DbType.Int16,
                direction, isNullable: false);

        public static DbParameter AddNullableInt16Parameter(
            this DbCommand command,
            string name,
            short? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<short?>(command, name, value, DbType.Int16,
                direction, isNullable: true);

        // =====================================================================
        // Int32 (DbType.Int32)
        // =====================================================================
        public static DbParameter AddInt32Parameter(
            this DbCommand command,
            string name,
            int value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<int>(command, name, value, DbType.Int32,
                direction, isNullable: false);

        public static DbParameter AddNullableInt32Parameter(
            this DbCommand command,
            string name,
            int? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<int?>(command, name, value, DbType.Int32,
                direction, isNullable: true);

        // =====================================================================
        // Int64 (DbType.Int64)
        // =====================================================================
        public static DbParameter AddInt64Parameter(
            this DbCommand command,
            string name,
            long value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<long>(command, name, value, DbType.Int64,
                direction, isNullable: false);

        public static DbParameter AddNullableInt64Parameter(
            this DbCommand command,
            string name,
            long? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<long?>(command, name, value, DbType.Int64,
                direction, isNullable: true);

        // =====================================================================
        // Object (DbType.Object)
        // =====================================================================
        public static DbParameter AddObjectParameter(
            this DbCommand command,
            string name,
            object value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<object>(command, name, value, DbType.Object,
                direction, isNullable: false);

        public static DbParameter AddNullableObjectParameter(
            this DbCommand command,
            string name,
            object? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<object?>(command, name, value, DbType.Object,
                direction, isNullable: true);

        // =====================================================================
        // SByte (DbType.SByte)
        // =====================================================================
        public static DbParameter AddSByteParameter(
            this DbCommand command,
            string name,
            sbyte value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<sbyte>(command, name, value, DbType.SByte,
                direction, isNullable: false);

        public static DbParameter AddNullableSByteParameter(
            this DbCommand command,
            string name,
            sbyte? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<sbyte?>(command, name, value, DbType.SByte,
                direction, isNullable: true);

        // =====================================================================
        // Single (DbType.Single)
        // =====================================================================
        public static DbParameter AddSingleParameter(
            this DbCommand command,
            string name,
            float value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<float>(command, name, value, DbType.Single,
                direction, isNullable: false);

        public static DbParameter AddNullableSingleParameter(
            this DbCommand command,
            string name,
            float? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<float?>(command, name, value, DbType.Single,
                direction, isNullable: true);

        // =====================================================================
        // String (DbType.String)
        // =====================================================================
        public static DbParameter AddStringParameter(
            this DbCommand command,
            string name,
            string value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string>(command, name, value, DbType.String,
                direction, isNullable: false, size: size);

        public static DbParameter AddNullableStringParameter(
            this DbCommand command,
            string name,
            string? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string?>(command, name, value, DbType.String,
                direction, isNullable: true, size: size);

        // =====================================================================
        // StringFixedLength (DbType.StringFixedLength)
        // =====================================================================
        public static DbParameter AddStringFixedLengthParameter(
            this DbCommand command,
            string name,
            string value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string>(command, name, value, DbType.StringFixedLength,
                direction, isNullable: false, size: size);

        public static DbParameter AddNullableStringFixedLengthParameter(
            this DbCommand command,
            string name,
            string? value,
            int? size = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string?>(command, name, value, DbType.StringFixedLength,
                direction, isNullable: true, size: size);

        // =====================================================================
        // Time (DbType.Time)
        // =====================================================================
        public static DbParameter AddTimeParameter(
            this DbCommand command,
            string name,
            TimeSpan value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<TimeSpan>(command, name, value, DbType.Time,
                direction, isNullable: false);

        public static DbParameter AddNullableTimeParameter(
            this DbCommand command,
            string name,
            TimeSpan? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<TimeSpan?>(command, name, value, DbType.Time,
                direction, isNullable: true);

        // =====================================================================
        // UInt16 (DbType.UInt16)
        // =====================================================================
        public static DbParameter AddUInt16Parameter(
            this DbCommand command,
            string name,
            ushort value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<ushort>(command, name, value, DbType.UInt16,
                direction, isNullable: false);

        public static DbParameter AddNullableUInt16Parameter(
            this DbCommand command,
            string name,
            ushort? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<ushort?>(command, name, value, DbType.UInt16,
                direction, isNullable: true);

        // =====================================================================
        // UInt32 (DbType.UInt32)
        // =====================================================================
        public static DbParameter AddUInt32Parameter(
            this DbCommand command,
            string name,
            uint value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<uint>(command, name, value, DbType.UInt32,
                direction, isNullable: false);

        public static DbParameter AddNullableUInt32Parameter(
            this DbCommand command,
            string name,
            uint? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<uint?>(command, name, value, DbType.UInt32,
                direction, isNullable: true);

        // =====================================================================
        // UInt64 (DbType.UInt64)
        // =====================================================================
        public static DbParameter AddUInt64Parameter(
            this DbCommand command,
            string name,
            ulong value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<ulong>(command, name, value, DbType.UInt64,
                direction, isNullable: false);

        public static DbParameter AddNullableUInt64Parameter(
            this DbCommand command,
            string name,
            ulong? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<ulong?>(command, name, value, DbType.UInt64,
                direction, isNullable: true);

        // =====================================================================
        // VarNumeric (DbType.VarNumeric)
        // =====================================================================
        public static DbParameter AddVarNumericParameter(
            this DbCommand command,
            string name,
            decimal value,
            byte? precision = null,
            byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<decimal>(command, name, value, DbType.VarNumeric,
                direction, isNullable: false, precision: precision, scale: scale);

        public static DbParameter AddNullableVarNumericParameter(
            this DbCommand command,
            string name,
            decimal? value,
            byte? precision = null,
            byte? scale = null,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<decimal?>(command, name, value, DbType.VarNumeric,
                direction, isNullable: true, precision: precision, scale: scale);

        // =====================================================================
        // Xml (DbType.Xml)
        // =====================================================================
        public static DbParameter AddXmlParameter(
            this DbCommand command,
            string name,
            string value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string>(command, name, value, DbType.Xml,
                direction, isNullable: false);

        public static DbParameter AddNullableXmlParameter(
            this DbCommand command,
            string name,
            string? value,
            ParameterDirection direction = ParameterDirection.Input)
            => AddParameterCore<string?>(command, name, value, DbType.Xml,
                direction, isNullable: true);


    }


}

