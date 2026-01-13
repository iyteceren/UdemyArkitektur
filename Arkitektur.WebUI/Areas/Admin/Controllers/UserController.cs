using Arkitektur.WebUI.DTOs.UserDtos;
using Arkitektur.WebUI.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController(IUserService _userService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var response = await _userService.GetAllAsync();
            return View(response.Data);
        }
        public async Task<IActionResult> RoleAssign(int id)
        {
            var response = await _userService.GetUserForRoleAssignAsync(id);

            return View(response.Data);
        }
        [HttpPost]
        public async Task<IActionResult> RoleAssign(List<AssignRoleDto> model)
        {
            await _userService.AssignRoleAsync(model);

            return RedirectToAction(nameof(Index));


        }
    }
}
