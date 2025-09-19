using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Business.Models.ToDoTask
{
    public class ToDoTaskDto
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
        public List<CategoryTypeDto>? Categories { get; set; }
        public string? Note { get; set; }

        public bool IsRepeating { get; set; }
        public int? RepeatInterval { get; set; }
        public RepeatTypeDto? RepeatType { get; set; }
        public List<DayOfWeek>? RepeatDays { get; set; }
    }
}
