using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Models.ToDoGroup;

namespace ToDoDatabase.Business.Interfaces
{
    public interface IToDoGroupService
    {
        Task<IEnumerable<ToDoGroupDto>> GetAllGroupsAsync();
        Task<ToDoGroupDto?> GetGroupByIdAsync(Guid id);
        Task<ToDoGroupDto?> CreateGroupAsync(ToDoGroupCreateDto request);
        Task<ToDoGroupDto?> UpdateGroupAsync(Guid id, ToDoGroupCreateDto request);
        Task<bool> DeleteGroupAsync(Guid id);
    }
}
