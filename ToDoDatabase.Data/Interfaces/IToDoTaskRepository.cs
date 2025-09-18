using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models.ToDoTaskModel;

namespace ToDoDatabase.Data.Interfaces
{
    public interface IToDoTaskRepository
    {
        Task<IEnumerable<ToDoTask>> GetAll(GetTasks getAll);
        Task<ToDoTask?> GetById(Guid id);
        Task<ToDoTask?> Create(ToDoTask entity);
        Task<ToDoTask?> Update(Guid id, ToDoTask entity);
        Task<bool> UpdateCompletionStatus(Guid id, bool isCompleted);
        Task<bool> MarkAsCompletedWithRecurrenceAsync(Guid id);
        Task<bool> UpdateImportanceStatus(Guid id, bool isImportant);
        Task<bool> Delete(Guid id);
        Task<bool> ChangePlannedDate(Guid id, DateOnly? date);
        Task<bool> ChangeRepeatance(Guid id, Repeatance? repeat);
        Task<bool> ChangeNote(Guid id, string? note);
        Task<bool> ChangeCategories(Guid id, List<CategoryType>? categories);
    }
}
