using ToDoDatabase.Data.Models;

namespace ToDoDatabase.API.Models.ToDoTask
{
    public class RepeatanceRequest
    {
        public int? RepeatInterval { get; set; }
        public RepeatType? RepeatType { get; set; }
        public List<DayOfWeek>? RepeatDays { get; set; }
    }
}
