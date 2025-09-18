using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Business.Models.ToDoTask
{
    public class GetTasksDto
    {
        public Guid? ListId { get; set; }
        public bool? IsImportant { get; set; }
        public DateOnly? PlannedDate { get; set; }
        public bool? WithPlannedDates { get; set; }
        public int Page {  get; set; }
        public int PageSize { get; set; }

    }
}
