using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.API.Models.ToDoTask
{
    public class ToDoTaskResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsImportant { get; set; }
        public DateOnly? PlannedDate { get; set; }
        public Guid? ListId { get; set; }
        public List<CategoryType>? Categories { get; set; }
        public string? Note { get; set; }

        public bool IsRepeating { get; set; }
        public int? RepeatInterval { get; set; }
        public RepeatType? RepeatType { get; set; }
        public List<DayOfWeek>? RepeatDays { get; set; }
    }
}
