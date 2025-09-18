using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models.ToDoList;

namespace ToDoDatabase.Data.Interfaces
{
    public interface IToDoListRepository
    {
        Task<IEnumerable<ToDoList>> GetAll(ToDoListPagination pagination);
        Task<ToDoList?> GetById(Guid id);
        Task<ToDoList?> Create(ToDoList entity);
        Task<ToDoList?> Update(Guid id, ToDoList entity);
        Task<bool> Delete(Guid id);
        Task<bool> ChangeGroup(Guid listId, Guid? groupId);
    }
}
