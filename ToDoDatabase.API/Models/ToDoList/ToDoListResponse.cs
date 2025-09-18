using ToDoDatabase.Data.Models;

namespace ToDoDatabase.API.Models.ToDoList
{
    public class ToDoListResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid? GroupId { get; set; }
    }
}
