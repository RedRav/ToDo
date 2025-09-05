using Microsoft.AspNetCore.Mvc;

namespace ToDoDatabase.API.Extensions
{
    public static class ControllerExtensions
    {
        public static IActionResult ToActionResult<TData>(this ControllerBase controllerBase, TData data)
        {
            if (data == null)
            {
                return controllerBase.NotFound();
            }
            return controllerBase.Ok(data);
        }
        public static IActionResult ToActionResult(this ControllerBase controllerBase, bool data)
        {
            if (data == false)
            {
                return controllerBase.BadRequest();
            }
            return controllerBase.Ok();
        }
    }
}
