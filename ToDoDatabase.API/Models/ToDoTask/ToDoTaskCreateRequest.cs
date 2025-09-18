using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.API.Models.ToDoTask
{
    public class ToDoTaskCreateRequest
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public Guid? ListId { get; set; }
        public DateOnly? PlannedDate { get; set; }

        public int? RepeatInterval { get; set; }
        public RepeatType? RepeatType { get; set; }
        public List<DayOfWeek>? RepeatDays { get; set; }
    }
}
