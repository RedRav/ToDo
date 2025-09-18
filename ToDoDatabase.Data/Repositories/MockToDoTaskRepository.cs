using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Interfaces;
using ToDoDatabase.Data.Models.ToDoTaskModel;

namespace ToDoDatabase.Data.Repositories
{
    public class MockToDoTaskRepository : IToDoTaskRepository
    {
        private readonly List<ToDoTask> _userTasks;

        public MockToDoTaskRepository()
        {
            _userTasks = new List<ToDoTask>();
        }

        public Task<bool> ChangeCategories(Guid id, List<CategoryType>? categories)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ChangeNote(Guid id, string? note)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ChangePlannedDate(Guid id, DateTime date)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ChangePlannedDate(Guid id, DateOnly date)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ChangePlannedDate(Guid id, DateOnly? date)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ChangeRepeatance(Guid id, Repeatance? repeat)
        {
            throw new NotImplementedException();
        }

        public Task<ToDoTask?> Create(ToDoTask entity)
        {
            _userTasks.Add(entity);
            return Task.FromResult<ToDoTask?>(entity);
        }

        public async Task<bool> Delete(ToDoTask entity)
        {
            var task = await GetById(entity.Id);
            if (task != null)
            {
                task.IsDeleted = true;
                return true;
            }
            return false;
        }

        public Task<bool> Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ToDoTask>> GetAll()
        {
            var notDeletedTasks = _userTasks.Where(task => task.IsDeleted == false);
            return Task.FromResult(notDeletedTasks.AsEnumerable());
        }

        public Task<IEnumerable<ToDoTask>> GetAll(GetTasks getAll)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ToDoTask>> GetAll(GetTasks getAll, int page, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ToDoTask>> GetAllWithoutFilters()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ToDoTask>> GetBaseListTasks()
        {
            throw new NotImplementedException();
        }

        public Task<ToDoTask?> GetById(Guid id)
        {
            var notDeletedTasks = _userTasks.Where(task => task.IsDeleted == false);
            var userTask = notDeletedTasks.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(userTask);
        }

        public Task<IEnumerable<ToDoTask>> GetByPlannedDate(DateTime date)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ToDoTask>> GetByPlannedDate(DateOnly date)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ToDoTask>> GetImportant()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ToDoTask>> GetPlanned()
        {
            throw new NotImplementedException();
        }

        public Task<bool> MarkAsCompletedWithRecurrenceAsync(Guid id)
        {
            throw new NotImplementedException();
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

        public Task<bool> UpdateCompletionStatus(Guid id, bool isCompleted)
        {
            var notDeletedTasks = _userTasks.Where(task => task.IsDeleted == false);
            var userTask = notDeletedTasks.FirstOrDefault(x => x.Id == id);
            if (userTask != null)
            {
                userTask.IsCompleted = isCompleted;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> UpdateImportanceStatus(Guid id, bool isImportant)
        {
            throw new NotImplementedException();
        }
    }
}
