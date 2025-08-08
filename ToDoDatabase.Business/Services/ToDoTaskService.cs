using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.BdModelsEntity;
using ToDoDatabase.Business.ControllersModels;

namespace ToDoDatabase.Business.Services
{
    public class ToDoTaskService : IToDoTaskService
    {
        public Task ChangeToDoTaskStatusAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<ToDoTask?> CreateToDoTaskAsync(ToDoTaskDto toDoTask)
        {
            throw new NotImplementedException();
        }

        public Task DeleteToDoTaskAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ToDoTask>> GetAllToDoTasksAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ToDoTask?> GetToDoTaskByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
