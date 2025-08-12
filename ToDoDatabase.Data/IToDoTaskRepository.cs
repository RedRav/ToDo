using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models;

namespace ToDoDatabase.Data
{
    public interface IToDoTaskRepository
    {
        Task<IEnumerable<ToDoTask>> GetAll();
        Task<ToDoTask?> GetByIdAsync(Guid id);
        Task<ToDoTask?> Create(ToDoTask entity);
        Task<ToDoTask?> Update(Guid id, ToDoTask entity);
        Task UpdateCompletionStatus(Guid id, bool IsCompleted);
        Task Delete(ToDoTask entity);
    }
}
