using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.BdModelsEntity;

namespace ToDoDatabase.Data
{
    public interface IToDoTaskRepository
    {
        IQueryable<ToDoTask> GetAll();
        Task<ToDoTask?> GetByIdAsync(Guid id);
        Task<ToDoTask?> Create(ToDoTask entity);
        void Delete(ToDoTask entity);
        void Update(ToDoTask entity);
    }
}
