using System.ComponentModel.DataAnnotations;

namespace ToDoDatabase.API.Models.ToDoTask
{
    public class GetTasksRequest
    {
        public Guid? ListId { get; set; }
        public bool? IsImportant { get; set; }
        public DateOnly? PlannedDate { get; set; }
        public bool? WithPlannedDates { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
