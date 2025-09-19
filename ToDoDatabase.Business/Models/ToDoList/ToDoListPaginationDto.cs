using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoDatabase.Business.Models.ToDoList
{
    public class ToDoListPaginationDto
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
