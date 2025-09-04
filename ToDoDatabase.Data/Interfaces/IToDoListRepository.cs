using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models;

namespace ToDoDatabase.Data.Interfaces
{
    public interface IToDoListRepository
    {
        Task<IEnumerable<ToDoList>> GetAll(int pageNumber, int pageSize);
        Task<ToDoList?> GetById(Guid id);
        Task<ToDoList?> Create(ToDoList entity);
        Task<ToDoList?> Update(Guid id, ToDoList entity);
        Task<bool> Delete(Guid id);
    }
}
