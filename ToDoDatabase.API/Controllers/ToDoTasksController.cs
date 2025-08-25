using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ToDoDatabase.API.Models;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models;

namespace ToDoDatabase.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToDoTasksController : ControllerBase
    {
        private readonly IToDoTaskService _toDoTaskService;

        public ToDoTasksController(IToDoTaskService toDoTaskService)
        {
            _toDoTaskService = toDoTaskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _toDoTaskService.GetAllToDoTasksAsync();
            var result = tasks.Select(x => new ToDoTaskResponse()
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                IsCompleted = x.IsCompleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
            });
            return Ok(result);
        }

        //Реализовать GetAllByListId(Guid id) который возвращает List задач запрашиваемого списка

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute]Guid id)
        {
            var task = await _toDoTaskService.GetToDoTaskByIdAsync(id);
            var result = new ToDoTaskResponse()
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
            };
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ToDoTaskCreateRequest request)
        {
            var taskCreateDto = new ToDoTaskCreateDto()
            {
                Title = request.Title,
                Description = request.Description,
            };
            var created = await _toDoTaskService.CreateToDoTaskAsync(taskCreateDto);
            var result = new ToDoTaskResponse()
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                IsCompleted = created.IsCompleted,
                CreatedAt = created.CreatedAt,
                UpdatedAt = created.UpdatedAt,
            };
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute]Guid id)
        {
            await _toDoTaskService.DeleteToDoTaskAsync(id);

            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, ToDoTaskCreateRequest request)
        {
            var updatedTask = new ToDoTaskCreateDto()
            {
                Title = request.Title,
                Description = request.Description,
            };
            var result = await _toDoTaskService.UpdateAsync(id, updatedTask);
            return Ok(result);
        }

        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> ChangeStatusToCompleted([FromRoute] Guid id)
        {
            await _toDoTaskService.MarkToDoTaskAsCompletedAsync(id);
            return Ok();
        }

        [HttpPatch("{id}/incomplete")]
        public async Task<IActionResult> ChangeStatusToIncompleted([FromRoute] Guid id)
        {   
            await _toDoTaskService.MarkToDoTaskAsIncompleteAsync(id);
            return Ok();
        }
    }
}
