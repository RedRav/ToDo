using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Data.Models.ToDoTaskModel
{
    public class ToDoTask
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public bool IsImportant { get; set; } = false;
        public DateOnly? PlannedDate { get; set; }
        public Guid? ListId { get; set; }
        public List<CategoryType>? Categories { get; set; }
        public string? Note {  get; set; }

        public bool IsRepeating { get; set; }
        public int? RepeatInterval { get; set; }
        public RepeatType? RepeatType { get; set; }
        public List<DayOfWeek>? RepeatDays { get; set; }
    }
}
