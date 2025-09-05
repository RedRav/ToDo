using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models;
using ToDoDatabase.Data.Interfaces;
using ToDoDatabase.Data.Models;

namespace ToDoDatabase.Business.Services
{
    public class ToDoGroupService : IToDoGroupService
    {
        public readonly IToDoGroupRepository _repository;

        public ToDoGroupService(IToDoGroupRepository repository)
        {
            _repository = repository;
        }

        public async Task<ToDoGroupDto> CreateGroupAsync(ToDoGroupCreateDto request)
        {
            var entity = request.Adapt<ToDoGroup>();

            var created = await _repository.Create(entity);
            if (created == null) return null;

            return created.Adapt<ToDoGroupDto>();
        }

        public async Task<bool> DeleteGroupAsync(Guid id)
        {
            var group = await _repository.GetById(id);
            if (group != null)
            {
                return await _repository.Delete(id);
            }
            return false;
        }

        public async Task<IEnumerable<ToDoGroupDto>> GetAllGroupsAsync()
        {
            var groups = await _repository.GetAll();
            return groups.Adapt<IEnumerable<ToDoGroupDto>>();
        }

        public async Task<ToDoGroupDto?> GetGroupByIdAsync(Guid id)
        {
            var group = await _repository.GetById(id);
            if (group == null) return null;

            return group.Adapt<ToDoGroupDto>();
        }

        public async Task<ToDoGroupDto> UpdateGroupAsync(Guid id, ToDoGroupCreateDto request)
        {
            var updated = await _repository.Update(id, request.Adapt<ToDoGroup>());
            if (updated == null) return null;
            
            return updated.Adapt<ToDoGroupDto>();
        }
    }
}
