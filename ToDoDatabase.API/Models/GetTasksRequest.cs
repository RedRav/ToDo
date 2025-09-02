using System.ComponentModel.DataAnnotations;

namespace ToDoDatabase.API.Models
{
    public class GetTasksRequest
    {
        public Guid? ListId { get; set; }
        public bool? IsImportant { get; set; }
        public DateOnly? PlannedDate { get; set; }
        public bool? WithPlannedDates { get; set; }
    }
}
