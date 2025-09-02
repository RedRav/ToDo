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
        public async Task<IActionResult> GetAll([FromQuery] GetTasksRequest getAllRequest, int page = 1, int pageSize = 10)
        {
            var dto = getAllRequest.Adapt<GetTasksDto>();

            var tasks = await _toDoTaskService.GetAllToDoTasksAsync(dto, page, pageSize);
            return Ok(tasks.Adapt<IEnumerable<ToDoTaskResponse>>());
        }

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
        public async Task<IActionResult> Update([FromRoute] Guid id, ToDoTaskUpdateRequest request)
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

        [HttpPatch("{id}/changePlannedDate")]
        public async Task<IActionResult> ChangePlannedDateOfToDoTask([FromRoute] Guid id, DateOnly date)
        {
            await _toDoTaskService.ChangePlannedDateAsync(id, date);
            return Ok();
        }
    }
}
