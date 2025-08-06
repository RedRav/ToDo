using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models;

namespace ToDoDatabase.Business.Services
{
    public class ToDoTaskService : IToDoTaskService
    {
        public void ChangeToDoTaskStatus(Guid id)
        {
            throw new NotImplementedException();
        }

        public void Create(ToDoTask toDoTask)
        {
            throw new NotImplementedException();
        }

        public void Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ToDoTask> GetAllToDoTasks()
        {
            throw new NotImplementedException();
        }

        public ToDoTask? GetToDoTask(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
