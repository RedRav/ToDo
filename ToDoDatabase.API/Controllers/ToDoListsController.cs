using FirebirdSql.Data.Services;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using ToDoDatabase.API.Extensions;
using ToDoDatabase.API.Models.ToDoList;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models.ToDoList;

namespace ToDoDatabase.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToDoListsController : ControllerBase
    {
        private readonly IToDoListService _listService;

        public ToDoListsController(IToDoListService listService)
        {
            _listService = listService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery]ToDoListPaginationRequest toDoListPaginationRequest)
        {
            var lists = await _listService.GetAllListsAsync(toDoListPaginationRequest.Adapt<ToDoListPaginationDto>());
            return this.ToActionResult(lists.Adapt<IEnumerable<ToDoListResponse>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var list = await _listService.GetListByIdAsync(id);
            return this.ToActionResult(list.Adapt<ToDoListResponse>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ToDoListCreateRequest request)
        {
            var listCreateDto = request.Adapt<ToDoListCreateDto>();
            var created = await _listService.CreateListAsync(listCreateDto);
            return this.ToActionResult(created.Adapt<ToDoListResponse>());
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, ToDoListCreateRequest request)
        {
            var updated = await _listService.UpdateListAsync(id, request.Adapt<ToDoListCreateDto>());
            return this.ToActionResult(updated.Adapt<ToDoListResponse>());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var success = await _listService.DeleteListAsync(id);
            return this.ToActionResult(success);
        }

        [HttpPatch("{listId}/changeGroup")]
        public async Task<IActionResult> ChangeGroup([FromRoute] Guid listId, Guid? groupId)
        {
            var success = await _listService.ChangeGroupAsync(listId, groupId);
            return this.ToActionResult(success);
        }
    }
}
