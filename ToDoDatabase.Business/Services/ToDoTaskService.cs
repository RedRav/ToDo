using Mapster;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
            if (entity.RepeatInterval != null)
            {
                entity.IsRepeating = true;
            }
            var created = await _repository.Create(entity);

            return created.Adapt<ToDoTaskDto>();
        }

        public async Task<bool> DeleteToDoTaskAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                return await _repository.Delete(toDoTask);
            }
            return false;
        }

        public async Task<IEnumerable<ToDoTaskDto>> GetAllToDoTasksAsync(GetTasksDto dto)
        {
            var toDoTasks = await _repository.GetAll(dto.Adapt<GetTasks>());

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

        public async Task<ToDoTaskDto?> UpdateAsync(Guid id, ToDoTaskCreateDto dto)
        {
            var toDoTask = dto.Adapt<ToDoTask>();
            var updatedTask = await _repository.Update(id, toDoTask);
            if (updatedTask != null)
            {
                return updatedTask.Adapt<ToDoTaskDto>();
            }
            return null;
        }

        public async Task<bool> MarkToDoTaskAsCompletedAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                if (toDoTask.IsRepeating)
                {
                    toDoTask.Id = Guid.NewGuid();
                    toDoTask.PlannedDate = GetNextPlannedDate(toDoTask);
                    await _repository.Create(toDoTask);
                }
                return await _repository.UpdateCompletionStatus(id, true);
            }
            return false;
        }

        public async Task<bool> MarkToDoTaskAsIncompleteAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                return await _repository.UpdateCompletionStatus(id, false);
            }
            return false;
        }

        public async Task<bool> MarkToDoTaskAsImportantAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                return await _repository.UpdateImportanceStatus(id, true);
            }
            return false;
        }

        public async Task<bool> MarkToDoTaskAsUnimportantAsync(Guid id)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                return await _repository.UpdateImportanceStatus(id, false);
            }
            return false;
        }

        public async Task<bool> ChangePlannedDateAsync(Guid id, DateOnly? date)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                return await _repository.ChangePlannedDate(id, date);
            }
            return false;
        }

        public async Task<bool> ChangeRepeatanceAsync(Guid id, RepeatanceDto? dto)
        {
            var toDoTask = await _repository.GetById(id);
            if (toDoTask != null)
            {
                return await _repository.ChangeRepeatance(id, dto.Adapt<Repeatance>());
            }
            return false;
        }

        private DateOnly? GetNextPlannedDate(ToDoTask toDoTask)
        {
            var interval = toDoTask.RepeatInterval;
            var currentPlannedDate = (DateOnly)toDoTask.PlannedDate;

            switch (toDoTask.RepeatType.Value)
            {
                case RepeatType.None:
                    return null;

                case RepeatType.Daily:
                    return currentPlannedDate.AddDays((int)interval);

                case RepeatType.Weekly:
                    foreach (var day in toDoTask.RepeatDays)
                    {
                        if ((int)day > (int)currentPlannedDate.DayOfWeek)
                        {
                            int diff = ((int)day - (int)currentPlannedDate.DayOfWeek + 7) % 7;
                            if (diff > 0)
                                return currentPlannedDate.AddDays(diff);
                        }
                    }
                    var first = toDoTask.RepeatDays[0];
                    int diffToFirst = ((int)first - (int)currentPlannedDate.DayOfWeek + 7) % 7;
                    return currentPlannedDate.AddDays(diffToFirst + 7 * ((int)interval - 1));


                case RepeatType.Monthly:
                    return currentPlannedDate.AddMonths((int)interval);

                case RepeatType.Yearly:
                    return currentPlannedDate.AddYears((int)interval);

                default:
                    return null;
            }
        }
    }
}
