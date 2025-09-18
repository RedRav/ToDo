using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Models.ToDoTask;

namespace ToDoDatabase.Business.Interfaces
{
    public interface IToDoTaskService
    {
        Task<IEnumerable<ToDoTaskDto>> GetAllToDoTasksAsync(GetTasksDto dto);
        Task<ToDoTaskDto?> GetToDoTaskByIdAsync(Guid id);
        Task<ToDoTaskDto?> CreateToDoTaskAsync (ToDoTaskCreateDto toDoTask);
        Task<ToDoTaskDto?> UpdateAsync(Guid id, ToDoTaskCreateDto toDoTask);
        Task<bool> DeleteToDoTaskAsync (Guid id);
        Task<bool> MarkToDoTaskAsCompletedAsync(Guid id);
        Task<bool> MarkToDoTaskAsIncompleteAsync(Guid id);
        Task<bool> MarkToDoTaskAsImportantAsync(Guid id);
        Task<bool> MarkToDoTaskAsUnimportantAsync(Guid id);
        Task<bool> ChangePlannedDateAsync(Guid id, DateOnly? date);
        Task<bool> ChangeRepeatanceAsync(Guid id, RepeatanceDto? dto);
        Task<bool> ChangeNoteAsync(Guid id, string note);
        Task<bool> ChangeCategoriesAsync(Guid id, List<CategoryTypeDto> categories);
    }
}
