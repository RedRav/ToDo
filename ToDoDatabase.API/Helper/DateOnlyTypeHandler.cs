using Dapper;
using System.Data;

namespace ToDoDatabase.API.Helper
{
    public class DateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
    {
        public override void SetValue(IDbDataParameter parameter, DateOnly value)
        {
            parameter.Value = value.ToDateTime(TimeOnly.MinValue);
            parameter.DbType = DbType.Date;
        }

        public override DateOnly Parse(object value)
        {
            if (value is DateTime dateTime)
                return DateOnly.FromDateTime(dateTime);

            if (value is DateOnly dateOnly)
                return dateOnly;

            throw new InvalidCastException($"Cannot convert {value.GetType()} to DateOnly");
        }
    }
}
