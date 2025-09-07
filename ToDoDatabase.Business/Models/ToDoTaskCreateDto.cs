using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models;

namespace ToDoDatabase.Business.Models
{
    public class ToDoTaskCreateDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public Guid? ListId { get; set; }
        public DateOnly? PlannedDate { get; set; }

        public int? RepeatInterval { get; set; }
        public RepeatType? RepeatType { get; set; }
        public List<DayOfWeek>? RepeatDays { get; set; }
    }
}
