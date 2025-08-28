using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Models;

namespace ToDoDatabase.Business.Interfaces
{
    public interface ISpecialToDoListService
    {
        Task<IEnumerable<ToDoTaskDto>> GetTasks(SpecialListType type);
    }
}
