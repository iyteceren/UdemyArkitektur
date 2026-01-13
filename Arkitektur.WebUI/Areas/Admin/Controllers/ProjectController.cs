using Arkitektur.WebUI.Services.ProjectServices;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectController(IProjectService _projectService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var response = await _projectService.GetAllAsync();
            return View(response.Data);
        }
    }
}
