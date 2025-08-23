using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models;
using ToDoDatabase.Data;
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
            var entity = new ToDoTask()
            {
                Title = dto.Title,
                Description = dto.Description,
            };

            var created = await _repository.Create(entity);
            
            return new ToDoTaskDto()
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                IsCompleted = created.IsCompleted,
                CreatedAt = created.CreatedAt,
                UpdatedAt = created.UpdatedAt,
            };
        }

        public async Task DeleteToDoTaskAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                await _repository.Delete(toDoTask);
            }
        }

        public async Task<IEnumerable<ToDoTaskDto>> GetAllToDoTasksAsync()
        {
            var toDoTasks = await _repository.GetAll();

            return toDoTasks.Select(dto => new ToDoTaskDto()
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt,
            });
        }

        public async Task<ToDoTaskDto?> GetToDoTaskByIdAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                return new ToDoTaskDto()
                {
                    Id = toDoTask.Id,
                    Title = toDoTask.Title,
                    Description = toDoTask.Description,
                    IsCompleted = toDoTask.IsCompleted,
                    CreatedAt = toDoTask.CreatedAt,
                    UpdatedAt = toDoTask.UpdatedAt,
                };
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
