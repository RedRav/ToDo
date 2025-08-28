using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models;
using ToDoDatabase.Data.Interfaces;

namespace ToDoDatabase.Business.Services
{
    public class SpecialToDoListService : ISpecialToDoListService
    {
        private readonly IToDoTaskRepository _taskRepository;

        public SpecialToDoListService(IToDoTaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<ToDoTaskDto>> GetTasks(SpecialListType type)
        {
            var tasks = type switch 
            {
                SpecialListType.MyDay => await _taskRepository.GetByPlannedDate(DateTime.UtcNow.Date),
                SpecialListType.Important => await _taskRepository.GetImportant(),
                SpecialListType.Planned => await _taskRepository.GetPlanned(),
                SpecialListType.Tasks => await _taskRepository.GetAllWithoutFilters(),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };

            return tasks.Adapt<IEnumerable<ToDoTaskDto>>();
        }
    }
}
