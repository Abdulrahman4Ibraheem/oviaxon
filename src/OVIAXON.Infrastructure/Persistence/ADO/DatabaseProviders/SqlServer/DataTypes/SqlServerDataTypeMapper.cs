namespace OVIAXON.Infrastructure.Persistence.ADO
{

    internal sealed class SqlServerDataTypeMapper : IDbDataTypeMapper<DbType>
    {
        public System.Type MapToSystemDataType(DbType dbDataType)
        {
            return dbDataType switch
            {
                DbType.AnsiString or DbType.AnsiStringFixedLength or
                DbType.String or DbType.StringFixedLength or
                DbType.Xml => typeof(string),

                DbType.Binary => typeof(byte[]),

                DbType.Boolean => typeof(bool),
                DbType.Byte => typeof(byte),
                DbType.SByte => typeof(sbyte),
                DbType.Int16 => typeof(short),
                DbType.UInt16 => typeof(ushort),
                DbType.Int32 => typeof(int),
                DbType.UInt32 => typeof(uint),
                DbType.Int64 => typeof(long),
                DbType.UInt64 => typeof(ulong),

                DbType.Single => typeof(float),
                DbType.Double => typeof(double),
                DbType.Decimal or DbType.Currency or DbType.VarNumeric => typeof(decimal),

                DbType.Date or DbType.DateTime or DbType.DateTime2 => typeof(DateTime),
                DbType.DateTimeOffset => typeof(DateTimeOffset),
                DbType.Time => typeof(TimeSpan),

                DbType.Guid => typeof(Guid),
                DbType.Object => typeof(object),

                _ => throw new ArgumentOutOfRangeException(nameof(dbDataType), dbDataType, $"Unsupported DbType: {dbDataType}")
            };
        }

        public DbType MapToDbDataType(System.Type systemDataType)
        {
            // معالجة الـ Nullable (مثلاً int?)
            systemDataType = Nullable.GetUnderlyingType(systemDataType) ?? systemDataType;

            if (systemDataType == typeof(string)) return DbType.String;
            if (systemDataType == typeof(byte[])) return DbType.Binary;
            if (systemDataType == typeof(bool)) return DbType.Boolean;
            if (systemDataType == typeof(byte)) return DbType.Byte;
            if (systemDataType == typeof(sbyte)) return DbType.SByte;
            if (systemDataType == typeof(short)) return DbType.Int16;
            if (systemDataType == typeof(ushort)) return DbType.UInt16;
            if (systemDataType == typeof(int)) return DbType.Int32;
            if (systemDataType == typeof(uint)) return DbType.UInt32;
            if (systemDataType == typeof(long)) return DbType.Int64;
            if (systemDataType == typeof(ulong)) return DbType.UInt64;
            if (systemDataType == typeof(float)) return DbType.Single;
            if (systemDataType == typeof(double)) return DbType.Double;
            if (systemDataType == typeof(decimal)) return DbType.Decimal;

            if (systemDataType == typeof(DateTime)) return DbType.DateTime2; // الأفضل لـ SQL Server
            if (systemDataType == typeof(DateTimeOffset)) return DbType.DateTimeOffset;
            if (systemDataType == typeof(TimeSpan)) return DbType.Time;
            if (systemDataType == typeof(Guid)) return DbType.Guid;

            // إذا كان نوعاً غير معروف، نعيده كـ Object
            return DbType.Object;
        }
        
    }

}