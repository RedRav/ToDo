using System.ComponentModel.DataAnnotations;

namespace ToDoDatabase.API.Models
{
    public class GetAllRequest
    {
        public required Guid ListId { get; set; }
    }
}
