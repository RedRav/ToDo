using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models.ToDoGroup;

namespace ToDoDatabase.Data.Interfaces
{
    public interface IToDoGroupRepository
    {
        Task<IEnumerable<ToDoGroup>> GetAll();
        Task<ToDoGroup?> GetById(Guid id);
        Task<ToDoGroup?> Create(ToDoGroup entity);
        Task<ToDoGroup?> Update(Guid id, ToDoGroup entity);
        Task<bool> Delete(Guid id);
    }
}
