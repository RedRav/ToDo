using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Business.Models.ToDoTask
{
    public class RepeatanceDto
    {
        public int? RepeatInterval { get; set; }
        public RepeatTypeDto? RepeatType { get; set; }
        public List<DayOfWeek>? RepeatDays { get; set; }
    }
}
