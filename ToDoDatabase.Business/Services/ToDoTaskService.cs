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
    public class ToDoTaskService : IToDoTaskService
    {
        private readonly IToDoTaskRepository _repository;

        public ToDoTaskService(IToDoTaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<ToDoTaskDto?> CreateToDoTaskAsync(ToDoTaskCreateDto dto)
        {
            var entity = dto.Adapt<ToDoTask>();

            var created = await _repository.Create(entity);

            return created.Adapt<ToDoTaskDto>();
        }

        public async Task DeleteToDoTaskAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                await _repository.Delete(toDoTask);
            }
        }

        public async Task<IEnumerable<ToDoTaskDto>> GetAllToDoTasksAsync(GetAllDto dto)
        {
            var toDoTasks = await _repository.GetAll(dto.Adapt<GetAll>());

            return toDoTasks.Adapt<IEnumerable<ToDoTaskDto>>();
        }

        public async Task<ToDoTaskDto?> GetToDoTaskByIdAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                return toDoTask.Adapt<ToDoTaskDto>();
            }
            return null;
        }

        public async Task MarkToDoTaskAsCompletedAsync(Guid id)
        {
            await _repository.UpdateCompletionStatus(id, true);
        }

        public async Task MarkToDoTaskAsIncompleteAsync(Guid id)
        {
            await _repository.UpdateCompletionStatus(id, false);
        }

        public async Task MarkToDoTaskAsImportantAsync(Guid id)
        {
            await _repository.UpdateImportanceStatus(id, true);
        }

        public async Task MarkToDoTaskAsUnimportantAsync(Guid id)
        {
            await _repository.UpdateImportanceStatus(id, false);
        }

        public async Task<ToDoTaskDto?> UpdateAsync(Guid id, ToDoTaskCreateDto dto)
        {
            var updated = new ToDoTask()
            {
                Title = dto.Title,
                Description = dto.Description,
            };
            var updatedTask = await _repository.Update(id, updated);
            if (updatedTask != null)
            {
                return new ToDoTaskDto()
                {
                    Id = updatedTask.Id,
                    Title = updatedTask.Title,
                    Description = updatedTask.Description,
                    IsCompleted = updatedTask.IsCompleted,
                    CreatedAt = updatedTask.CreatedAt,
                    UpdatedAt = updatedTask.UpdatedAt,
                };
            }
            return null;
        }

    }
}
