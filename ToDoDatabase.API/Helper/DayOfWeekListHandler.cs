using Dapper;
using System.Data;

namespace ToDoDatabase.API.Helper
{
    public class DayOfWeekListHandler : SqlMapper.TypeHandler<List<DayOfWeek>>
    {
        public override void SetValue(IDbDataParameter parameter, List<DayOfWeek> value)
        {
            parameter.Value = string.Join(", ", value);
        }

        public override List<DayOfWeek> Parse(object value)
        {
            var str = value as string ?? "";
            return str
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => Enum.Parse<DayOfWeek>(x.Trim()))
                .ToList();
        }
    }
}
