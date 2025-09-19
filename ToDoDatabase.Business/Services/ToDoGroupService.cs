using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models.ToDoGroup;
using ToDoDatabase.Data.Interfaces;
using ToDoDatabase.Data.Models.ToDoGroup;

namespace ToDoDatabase.Business.Services
{
    public class ToDoGroupService : IToDoGroupService
    {
        public readonly IToDoGroupRepository _repository;

        public ToDoGroupService(IToDoGroupRepository repository)
        {
            _repository = repository;
        }

        public async Task<ToDoGroupDto?> CreateGroupAsync(ToDoGroupCreateDto request)
        {
            var entity = request.Adapt<ToDoGroup>();
            var created = await _repository.Create(entity);

            return created?.Adapt<ToDoGroupDto>();
        }

        public Task<bool> DeleteGroupAsync(Guid id)
        {
            return _repository.Delete(id);
        }

        public async Task<IEnumerable<ToDoGroupDto>> GetAllGroupsAsync()
        {
            var groups = await _repository.GetAll();

            return groups.Adapt<IEnumerable<ToDoGroupDto>>();
        }

        public async Task<ToDoGroupDto?> GetGroupByIdAsync(Guid id)
        {
            var group = await _repository.GetById(id);

            return group?.Adapt<ToDoGroupDto>();
        }

        public async Task<ToDoGroupDto?> UpdateGroupAsync(Guid id, ToDoGroupCreateDto request)
        {
            var updated = await _repository.Update(id, request.Adapt<ToDoGroup>());

            return updated?.Adapt<ToDoGroupDto>();
        }
    }
}
