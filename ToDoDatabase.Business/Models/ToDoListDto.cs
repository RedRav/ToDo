using ToDoDatabase.Data.Models;

namespace ToDoDatabase.Business.Models
{
    public class ToDoListDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
    }
}
