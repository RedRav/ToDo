using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Models;

namespace ToDoDatabase.Business.Interfaces
{
    public interface IToDoTaskService
    {
        IEnumerable<ToDoTask> GetAllToDoTasks();
        ToDoTask? GetToDoTask(Guid id);
        void Create (ToDoTask toDoTask);
        void Delete (Guid id);
        void ChangeToDoTaskStatus (Guid id);
    }
}
