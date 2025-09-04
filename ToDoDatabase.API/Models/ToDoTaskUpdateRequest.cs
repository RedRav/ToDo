namespace ToDoDatabase.API.Models
{
    public class ToDoTaskUpdateRequest
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
    }
}
