using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models;

namespace ToDoDatabase.Data
{
    public class MockToDoTaskRepository : IToDoTaskRepository
    {
        private readonly List<ToDoTask> _userTasks;

        public MockToDoTaskRepository(List<ToDoTask> initialData)
        {
            _userTasks = initialData ?? new List<ToDoTask>();
        }
        public MockToDoTaskRepository()
        {
            _userTasks = new List<ToDoTask>();
        }

        public Task<ToDoTask?> Create(ToDoTask entity)
        {
            if (entity == null) return null;

            _userTasks.Add(entity);
            return Task.FromResult<ToDoTask?>(entity);
        }

        public Task Delete(ToDoTask entity)
        {
            var task = GetById(entity.Id).Result;
            if (task != null)
            {
                task.IsDeleted = true;
            }
            return Task.CompletedTask;
        }

        public Task<IEnumerable<ToDoTask>> GetAll()
        {
            var notDeletedTasks = _userTasks.Where(task => task.IsDeleted == false);
            return Task.FromResult(notDeletedTasks.AsEnumerable());
        }

        public Task<ToDoTask?> GetById(Guid id)
        {
            var notDeletedTasks = _userTasks.Where(task => task.IsDeleted == false);
            var userTask = notDeletedTasks.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(userTask);
        }

        public Task<ToDoTask?> Update(Guid id, ToDoTask entity)
        {
            var notDeletedTasks = _userTasks.Where(task => task.IsDeleted == false);
            var userTask = notDeletedTasks.FirstOrDefault(x => x.Id == id);
            if (userTask != null)
            {
                userTask.Title = entity.Title;
                userTask.Description = entity.Description;
            }
            return Task.FromResult(userTask);
        }

        public Task UpdateCompletionStatus(Guid id, bool isCompleted)
        {
            var notDeletedTasks = _userTasks.Where(task => task.IsDeleted == false);
            var userTask = notDeletedTasks.FirstOrDefault(x => x.Id == id);
            if (userTask != null)
            {
                userTask.IsCompleted = isCompleted;
            }
            return Task.CompletedTask;
        }
    }
}
