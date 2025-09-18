using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ToDoDatabase.Business.Interfaces;
using System.Linq;
using ToDoDatabase.API.Extensions;
using ToDoDatabase.API.Models.ToDoTask;
using ToDoDatabase.Business.Models.ToDoTask;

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
        public async Task<IActionResult> GetAll([FromQuery] GetTasksRequest getAllRequest)
        {
            var dto = getAllRequest.Adapt<GetTasksDto>();

            var tasks = await _toDoTaskService.GetAllToDoTasksAsync(dto);
            return this.ToActionResult(tasks.Adapt<IEnumerable<ToDoTaskResponse>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var task = await _toDoTaskService.GetToDoTaskByIdAsync(id);
            return this.ToActionResult(task.Adapt<ToDoTaskResponse>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ToDoTaskCreateRequest request)
        {
            var taskCreateDto = request.Adapt<ToDoTaskCreateDto>();
            var created = await _toDoTaskService.CreateToDoTaskAsync(taskCreateDto);
            return this.ToActionResult(created.Adapt<ToDoTaskResponse>());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var success = await _toDoTaskService.DeleteToDoTaskAsync(id);
            return this.ToActionResult(success);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, ToDoTaskUpdateRequest request)
        {
            var updatedTask = request.Adapt<ToDoTaskCreateDto>();
            var updated = await _toDoTaskService.UpdateAsync(id, updatedTask);
            return this.ToActionResult(updated.Adapt<ToDoTaskResponse>());
        }

        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> ChangeStatusToCompleted([FromRoute] Guid id)
        {
            var success = await _toDoTaskService.MarkToDoTaskAsCompletedAsync(id);
            return this.ToActionResult(success);
        }

        [HttpPatch("{id}/incomplete")]
        public async Task<IActionResult> ChangeStatusToIncompleted([FromRoute] Guid id)
        {
            var success = await _toDoTaskService.MarkToDoTaskAsIncompleteAsync(id);
            return this.ToActionResult(success);
        }

        [HttpPatch("{id}/important")]
        public async Task<IActionResult> ChangeStatusToImportant([FromRoute] Guid id)
        {
            var success = await _toDoTaskService.MarkToDoTaskAsImportantAsync(id);
            return this.ToActionResult(success);
        }

        [HttpPatch("{id}/unimportant")]
        public async Task<IActionResult> ChangeStatusToUnimportant([FromRoute] Guid id)
        {
            var success = await _toDoTaskService.MarkToDoTaskAsUnimportantAsync(id);
            return this.ToActionResult(success);
        }

        [HttpPatch("{id}/changePlannedDate")]
        public async Task<IActionResult> ChangePlannedDateOfToDoTask([FromRoute] Guid id, [FromBody] DateOnly? date)
        {
            var success = await _toDoTaskService.ChangePlannedDateAsync(id, date);
            return this.ToActionResult(success);
        }

        [HttpPatch("{id}/changeRepeatance")]
        public async Task<IActionResult> ChangeRepeatance([FromRoute] Guid id, [FromBody] RepeatanceRequest? repeatanceRequest)
        {
            var success = await _toDoTaskService.ChangeRepeatanceAsync(id, repeatanceRequest.Adapt<RepeatanceDto>());
            return this.ToActionResult(success);
        }

        [HttpPatch("{id}/changeNote")]
        public async Task<IActionResult> ChangeNote([FromRoute] Guid id, [FromBody] string note)
        {
            var success = await _toDoTaskService.ChangeNoteAsync(id, note);
            return this.ToActionResult(success);
        }

        [HttpPatch("{id}/changeCategories")]
        public async Task<IActionResult> ChangeCategories([FromRoute] Guid id, [FromBody] List<CategoryType> categories)
        {
            var success = await _toDoTaskService.ChangeCategoriesAsync(id, categories.Adapt<List<CategoryTypeDto>>());
            return this.ToActionResult(success);
        }
    }
}
