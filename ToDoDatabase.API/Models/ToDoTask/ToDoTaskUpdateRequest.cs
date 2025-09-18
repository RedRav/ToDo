namespace ToDoDatabase.API.Models.ToDoTask
{
    public class ToDoTaskUpdateRequest
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
    }
}
