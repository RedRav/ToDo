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
        Task<IEnumerable<ToDoTaskDto>> GetAllToDoTasksAsync(GetTasksDto dto, int page, int pageSize);
        Task<ToDoTaskDto?> GetToDoTaskByIdAsync(Guid id);
        Task<ToDoTaskDto?> CreateToDoTaskAsync (ToDoTaskCreateDto toDoTask);
        Task<ToDoTaskDto?> UpdateAsync(Guid id, ToDoTaskCreateDto toDoTask);
        Task DeleteToDoTaskAsync (Guid id);
        Task MarkToDoTaskAsCompletedAsync(Guid id);
        Task MarkToDoTaskAsIncompleteAsync(Guid id);
        Task MarkToDoTaskAsImportantAsync(Guid id);
        Task MarkToDoTaskAsUnimportantAsync(Guid id);
        Task ChangePlannedDateAsync(Guid id, DateOnly date);
    }
}
