using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.BdModelsEntity;
using ToDoDatabase.Business.ControllersModels;

namespace ToDoDatabase.Business.Interfaces
{
    public interface IToDoTaskService
    {
        Task<IEnumerable<ToDoTask>> GetAllToDoTasksAsync();
        Task<ToDoTask?> GetToDoTaskByIdAsync(Guid id);
        Task<ToDoTask?> CreateToDoTaskAsync (ToDoTaskDto toDoTask);
        Task DeleteToDoTaskAsync (Guid id);
        Task ChangeToDoTaskStatusAsync (Guid id);
    }
}
