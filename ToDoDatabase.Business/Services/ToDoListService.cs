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

        public ToDoListService(IToDoListRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ToDoListDto>> GetAllListsAsync()
        {
            var lists = await _repository.GetAll();

            return lists.Select(list => new ToDoListDto
            {
                Id = list.Id,
                Title = list.Title,
            });
        }

        public async Task<ToDoListDto?> GetListByIdAsync(Guid id)
        {
            var list = await _repository.GetById(id);
            if (list == null) return null;

            return new ToDoListDto()
            {
                Id = list.Id,
                Title = list.Title,
            };
        }

        public async Task<ToDoListDto> CreateListAsync(ToDoListCreateDto request)
        {
            var entity = new ToDoList()
            {
                Title = request.Title,
            };

            var created = await _repository.Create(entity);
            if (created == null) return null;

            return new ToDoListDto()
            {
                Id = created.Id,
                Title = created.Title,
            };
        }

        public async Task<ToDoListDto> UpdateListAsync(Guid id, ToDoListCreateDto request)
        {
            var entity = new ToDoList()
            {
                Title = request.Title,
            };

            var updated = await _repository.Update(id, entity);
            if (updated == null) return null;

            return new ToDoListDto()
            {
                Id = updated.Id,
                Title = updated.Title,
            };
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
    }
}
