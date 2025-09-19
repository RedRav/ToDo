using Dapper;
using System.Data;
using ToDoDatabase.Data.Models.ToDoTaskModel;

namespace ToDoDatabase.API.Helper
{
    public class CategoryTypeHandler : SqlMapper.TypeHandler<List<CategoryType>>
    {
        public override void SetValue(IDbDataParameter parameter, List<CategoryType> value)
        {
            parameter.Value = string.Join(", ", value);
        }

        public override List<CategoryType> Parse(object value)
        {
            var str = value as string ?? "";
            return str
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => Enum.Parse<CategoryType>(x.Trim()))
                .ToList();
        }
    }
}
