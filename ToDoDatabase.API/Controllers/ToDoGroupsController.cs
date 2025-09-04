using Mapster;
using Microsoft.AspNetCore.Mvc;
using ToDoDatabase.API.Models;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models;

namespace ToDoDatabase.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToDoGroupsController : ControllerBase
    {
        public readonly IToDoGroupService _groupService;

        public ToDoGroupsController(IToDoGroupService groupService)
        {
            _groupService = groupService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var groups = await _groupService.GetAllGroupsAsync();
            return Ok(groups.Adapt<IEnumerable<ToDoGroupResponse>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var group = await _groupService.GetGroupByIdAsync(id);
            return Ok(group.Adapt<ToDoGroupResponse>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ToDoGroupCreateRequest request)
        {
            var groupCreateDto = request.Adapt<ToDoGroupCreateDto>();
            var created = await _groupService.CreateGroupAsync(groupCreateDto);
            return Ok(created.Adapt<ToDoGroupResponse>());
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, ToDoGroupCreateRequest request)
        {
            var groupCreateDto = request.Adapt<ToDoGroupCreateDto>();
            var updated = await _groupService.UpdateGroupAsync(id, groupCreateDto);
            if (updated == null)
                return NotFound();
            return Ok(updated.Adapt<ToDoGroupResponse>());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var success = await _groupService.DeleteGroupAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
