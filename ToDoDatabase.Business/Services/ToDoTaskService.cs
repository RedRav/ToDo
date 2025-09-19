using Mapster;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models.ToDoTask;
using ToDoDatabase.Data.Interfaces;
using ToDoDatabase.Data.Models.ToDoTaskModel;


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
            if (entity.RepeatInterval != null)
            {
                entity.IsRepeating = true;
            }
            var created = await _repository.Create(entity);

            return created.Adapt<ToDoTaskDto>();
        }

        public Task<bool> DeleteToDoTaskAsync(Guid id)
        {
            return _repository.Delete(id);
        }

        public async Task<IEnumerable<ToDoTaskDto>> GetAllToDoTasksAsync(GetTasksDto dto)
        {
            var toDoTasks = await _repository.GetAll(dto.Adapt<GetTasks>());

            return toDoTasks.Adapt<IEnumerable<ToDoTaskDto>>();
        }

        public async Task<ToDoTaskDto?> GetToDoTaskByIdAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            return toDoTask?.Adapt<ToDoTaskDto>();
        }

        public async Task<ToDoTaskDto?> UpdateAsync(Guid id, ToDoTaskCreateDto dto)
        {
            var toDoTask = dto.Adapt<ToDoTask>();
            var updatedTask = await _repository.Update(id, toDoTask);

            return updatedTask?.Adapt<ToDoTaskDto>();
        }

        public async Task<bool> MarkToDoTaskAsCompletedAsync(Guid id)
        {
            return await _repository.MarkAsCompletedWithRecurrenceAsync(id);
        }

        public Task<bool> MarkToDoTaskAsIncompleteAsync(Guid id)
        {
            return _repository.UpdateCompletionStatus(id, false);
        }

        public Task<bool> MarkToDoTaskAsImportantAsync(Guid id)
        {
            return _repository.UpdateImportanceStatus(id, true);
        }

        public Task<bool> MarkToDoTaskAsUnimportantAsync(Guid id)
        {
            return _repository.UpdateImportanceStatus(id, false);
        }

        public Task<bool> ChangePlannedDateAsync(Guid id, DateOnly? date)
        {
            return _repository.ChangePlannedDate(id, date);
        }

        public Task<bool> ChangeRepeatanceAsync(Guid id, RepeatanceDto? dto)
        {
            return _repository.ChangeRepeatance(id, dto.Adapt<Repeatance>());
        }

        public Task<bool> ChangeNoteAsync(Guid id, string? note)
        {
            return _repository.ChangeNote(id, note);
        }
        
        public Task<bool> ChangeCategoriesAsync(Guid id, List<CategoryTypeDto>? categories)
        {
            return _repository.ChangeCategories(id, categories?.Adapt<List<CategoryType>>());
        }
    }
}
