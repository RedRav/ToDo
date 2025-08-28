using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models;

namespace ToDoDatabase.Data.Interfaces
{
    public interface IToDoTaskRepository
    {
        Task<IEnumerable<ToDoTask>> GetAll(GetAll getAll);
        Task<ToDoTask?> GetById(Guid id);
        Task<ToDoTask?> Create(ToDoTask entity);
        Task<ToDoTask?> Update(Guid id, ToDoTask entity);
        Task<bool> UpdateCompletionStatus(Guid id, bool isCompleted);
        Task<bool> UpdateImportanceStatus(Guid id, bool isImportant);
        Task<bool> Delete(ToDoTask entity);
        Task<IEnumerable<ToDoTask>> GetByPlannedDate(DateTime date);
        Task<IEnumerable<ToDoTask>> GetImportant();
        Task<IEnumerable<ToDoTask>> GetPlanned();
        Task<IEnumerable<ToDoTask>> GetAllWithoutFilters();
    }
}
