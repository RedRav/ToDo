using ToDoDatabase.Data.Models;

namespace ToDoDatabase.API.Models
{
    public class ToDoListResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
    }
}
