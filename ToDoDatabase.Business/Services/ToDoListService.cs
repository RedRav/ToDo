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
    public class ToDoListService : IToDoListService
    {
        private readonly IToDoListRepository _repository;
        private readonly IToDoGroupRepository _groupRepository;

        public ToDoListService(IToDoListRepository repository, IToDoGroupRepository groupRepository)
        {
            _repository = repository;
            _groupRepository = groupRepository;
        }

        public async Task<IEnumerable<ToDoListDto>> GetAllListsAsync(ToDoListPaginationDto paginationDto)
        {
            var lists = await _repository.GetAll(paginationDto.Adapt<ToDoListPagination>());

            return lists.Adapt<IEnumerable<ToDoListDto>>();
        }

        public async Task<ToDoListDto?> GetListByIdAsync(Guid id)
        {
            var list = await _repository.GetById(id);
            if (list == null) return null;

            return list.Adapt<ToDoListDto>();
        }

        public async Task<ToDoListDto> CreateListAsync(ToDoListCreateDto request)
        {
            var entity = request.Adapt<ToDoList>();

            var created = await _repository.Create(entity);
            if (created == null) return null;

            return created.Adapt<ToDoListDto>();
        }

        public async Task<ToDoListDto> UpdateListAsync(Guid id, ToDoListCreateDto request)
        {
            var entity = request.Adapt<ToDoList>();

            var updated = await _repository.Update(id, entity);
            if (updated == null) return null;

            return updated.Adapt<ToDoListDto>();
        }

        public async Task<bool> DeleteListAsync(Guid id)
        {
            var list = await _repository.GetById(id);
            if (list != null)
            {
                return await _repository.Delete(id);
            }
            return false;
        }

        public async Task<bool> ChangeGroupAsync(Guid listId, Guid? groupId)
        {
            var list = await _repository.GetById(listId);
            if (list == null) return false;

            if (groupId != null)
            {
                var group = await _groupRepository.GetById((Guid)groupId);
                if (group == null) return false;
            }

            var success = await _repository.ChangeGroup(listId, groupId);
            return success;
        }
    }
}
