using FirebirdSql.Data.Services;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using ToDoDatabase.API.Models;
using ToDoDatabase.Business.Interfaces;
using ToDoDatabase.Business.Models;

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
        public async Task<IActionResult> GetAll()
        {
            var lists = await _listService.GetAllListsAsync();

            return Ok(lists.Adapt<IEnumerable<ToDoListResponse>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var list = await _listService.GetListByIdAsync(id);
            return Ok(list.Adapt<ToDoListResponse>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ToDoListCreateRequest request)
        {
            var listCreateDto = request.Adapt<ToDoListCreateDto>();
            var created = await _listService.CreateListAsync(listCreateDto);
            return Ok(created.Adapt<ToDoListResponse>());
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, ToDoListCreateRequest request)
        {
            var updated = await _listService.UpdateListAsync(id, request.Adapt<ToDoListCreateDto>());
            if (updated == null)
                return NotFound();
            return Ok(updated.Adapt<ToDoListResponse>());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            //Либо реализовать функционал удаления здесь, либо реализовать каскадное удаление в слое БД
            var success = await _listService.DeleteListAsync(id);
            if (!success)
                return NotFound();

            return Ok();
        }
    }
}
