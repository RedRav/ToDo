using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ToDoDatabase.Business.ControllersModels;
using ToDoDatabase.Business.Interfaces;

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
            var result = await _toDoTaskService.GetAllToDoTasksAsync();

            return Ok(result);
        }

        [HttpGet("task/{id}")]
        public async Task<IActionResult> GetById([FromRoute]Guid id)
        {
            var result = await _toDoTaskService.GetToDoTaskByIdAsync(id);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ToDoTaskDto toDoTaskDto)
        {
            var result = await _toDoTaskService.CreateToDoTaskAsync(toDoTaskDto);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete([FromRoute]Guid id)
        {
            await _toDoTaskService.DeleteToDoTaskAsync(id);

            return Ok();
        }

        [HttpPatch("change_status/{id}")]
        public async Task<IActionResult> ChangeStatus([FromRoute] Guid id)
        {
            await _toDoTaskService.ChangeToDoTaskStatusAsync(id);

            return Ok();
        }
    }
}
