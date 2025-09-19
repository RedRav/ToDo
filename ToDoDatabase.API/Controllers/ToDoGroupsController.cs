using Mapster;
using Microsoft.AspNetCore.Mvc;
using ToDoDatabase.API.Extensions;
using ToDoDatabase.API.Models.ToDoGroup;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models.ToDoGroup;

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
            return this.ToActionResult(groups.Adapt<IEnumerable<ToDoGroupResponse>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var group = await _groupService.GetGroupByIdAsync(id);
            return this.ToActionResult(group.Adapt<ToDoGroupResponse>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ToDoGroupCreateOrUpdateRequest request)
        {
            var groupCreateDto = request.Adapt<ToDoGroupCreateDto>();
            var created = await _groupService.CreateGroupAsync(groupCreateDto);
            return this.ToActionResult(created.Adapt<ToDoGroupResponse>());
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, ToDoGroupCreateOrUpdateRequest request)
        {
            var groupCreateDto = request.Adapt<ToDoGroupCreateDto>();
            var updated = await _groupService.UpdateGroupAsync(id, groupCreateDto);
            return this.ToActionResult(updated.Adapt<ToDoGroupResponse>());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var success = await _groupService.DeleteGroupAsync(id);
            return this.ToActionResult(success);
        }
    }
}
