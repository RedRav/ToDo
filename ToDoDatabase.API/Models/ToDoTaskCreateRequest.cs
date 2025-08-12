using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.API.Models
{
    public class ToDoTaskCreateRequest
    {
        public string Title { get; set; }
        public string? Description { get; set; }
    }
}
