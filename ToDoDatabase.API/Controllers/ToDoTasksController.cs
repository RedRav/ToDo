using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ToDoDatabase.API.Models;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models;
using System.Linq;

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
        public async Task<IActionResult> GetAll([FromQuery] GetAllRequest getAllRequest)
        {
            var dto = getAllRequest.Adapt<GetAllDto>();

            var tasks = await _toDoTaskService.GetAllToDoTasksAsync(dto);
            return Ok(tasks.Adapt<IEnumerable<ToDoTaskResponse>>());
        }

        //Реализовать GetAllByListId(Guid id) который возвращает List задач запрашиваемого списка
        /*[HttpGet]
        public async Task<IActionResult> GetAllByListId(Guid listId)
        {
            var tasks = await _toDoTaskService.GetAllToDoTasksAsync();
        }
        */

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var task = await _toDoTaskService.GetToDoTaskByIdAsync(id);
            return Ok(task.Adapt<ToDoTaskResponse>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ToDoTaskCreateRequest request)
        {
            var taskCreateDto = request.Adapt<ToDoTaskCreateDto>();
            var created = await _toDoTaskService.CreateToDoTaskAsync(taskCreateDto);
            return Ok(created.Adapt<ToDoTaskResponse>());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            await _toDoTaskService.DeleteToDoTaskAsync(id);

            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, ToDoTaskCreateRequest request)
        {
            var updatedTask = request.Adapt<ToDoTaskCreateDto>();
            var updated = await _toDoTaskService.UpdateAsync(id, updatedTask);
            return Ok(updated.Adapt<ToDoTaskResponse>());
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

        [HttpPatch("{id}/important")]
        public async Task<IActionResult> ChangeStatusToImportant([FromRoute] Guid id)
        {
            await _toDoTaskService.MarkToDoTaskAsImportantAsync(id);
            return Ok();
        }

        [HttpPatch("{id}/unimportant")]
        public async Task<IActionResult> ChangeStatusToUnimportant([FromRoute] Guid id)
        {
            await _toDoTaskService.MarkToDoTaskAsUnimportantAsync(id);
            return Ok();
        }
    }
}
