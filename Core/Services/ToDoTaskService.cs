using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.BdModelsEntity;
using ToDoDatabase.Business.ControllersModels;
using ToDoDatabase.Data;
using Microsoft.EntityFrameworkCore;

namespace ToDoDatabase.Business.Services
{
    public class ToDoTaskService : IToDoTaskService
    {
        private readonly IToDoTaskRepository _repository;

        public ToDoTaskService(IToDoTaskRepository repository)
        {
            _repository = repository;
        }

        public async Task ChangeToDoTaskStatusAsync(Guid id)
        {
            var toDoTask = await _repository.GetByIdAsync(id);
            if (toDoTask != null)
            {
                toDoTask.IsCompleted = !toDoTask.IsCompleted;
                _repository.Update(toDoTask);
            }
        }

        public async Task<ToDoTask?> CreateToDoTaskAsync(ToDoTaskDto toDoTaskDto)
        {
            var toDoTask = new ToDoTask()
            {
                Title = toDoTaskDto.Title,
                Description = toDoTaskDto.Description,
            };
            return await _repository.Create(toDoTask);
        }

        public async Task DeleteToDoTaskAsync(Guid id)
        {
            var toDoTask = await _repository.GetByIdAsync(id);
            if (toDoTask != null)
            {
                _repository.Delete(toDoTask);
            }
        }

        public async Task<IEnumerable<ToDoTask>> GetAllToDoTasksAsync()
        {
            //return await _repository.GetAll().ToListAsync();
            return _repository.GetAll().ToList();
        }

        public async Task<ToDoTask?> GetToDoTaskByIdAsync(Guid id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
