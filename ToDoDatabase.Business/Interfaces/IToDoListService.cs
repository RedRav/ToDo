using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Models;

namespace ToDoDatabase.Business.Interfaces
{
    public interface IToDoListService
    {
        Task<IEnumerable<ToDoListDto>> GetAllListsAsync(int page, int pageSize);
        Task<ToDoListDto?> GetListByIdAsync(Guid id);
        Task<ToDoListDto> CreateListAsync(ToDoListCreateDto request);
        Task<ToDoListDto> UpdateListAsync(Guid id, ToDoListCreateDto request);
        Task<bool> DeleteListAsync(Guid id);
    }
}
