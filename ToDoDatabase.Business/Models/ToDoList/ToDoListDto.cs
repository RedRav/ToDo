using ToDoDatabase.Data.Models;

namespace ToDoDatabase.Business.Models.ToDoList
{
    public class ToDoListDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
