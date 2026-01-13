using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.AboutDtos;
using Arkitektur.Business.DTOS.ProjectDtos;
using Arkitektur.Business.Services.AboutServices;
using Arkitektur.Business.Services.ProjectServices;
using Arkitektur.WebUI.DTOS.ProjectDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController(IProjectService projectService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ResultProjectDto>>> GetAll()
        {
            var response = await projectService.GetAllAsync();
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
        [HttpGet("WithCategories")]
        public async Task<IActionResult> GetProjectsWithCategories()
        {
            var values = await projectService.GetProjectsWithCategories();
            return Ok(values); // 'values' zaten BaseResult<List<ResultProjectDto>> tipinde, tekrar BaseResult.Success ile sarmaya gerek yok
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ResultProjectDto>> GetById(int id)
        {
            var response = await projectService.GetByIdAsync(id);
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProjectDto projectDto)
        {
            var response = await projectService.CreateAsync(projectDto);
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateProjectDto projectDto)
        {
            var response = await projectService.UpdateAsync(projectDto);
            return response.IsSuccessful ? Ok() : BadRequest(response);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await projectService.DeleteAsync(id);
            return response.IsSuccessful ? Ok() : BadRequest(response);
        }
    }
}
