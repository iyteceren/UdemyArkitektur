using Arkitektur.Business.DTOS.AboutDtos;
using Arkitektur.Business.DTOS.CategoryDtos;
using Arkitektur.Business.Services.AboutServices;
using Arkitektur.Business.Services.CategoryServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CategoriesController(ICategoryService categoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ResultCategoryDto>>> GetAll()
        {
            var response = await categoryService.GetAllAsync();
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResultCategoryDto>> GetById(int id)
        {
            var response = await categoryService.GetByIdAsync(id);
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto categoryDto)
        {
            var response = await categoryService.CreateAsync(categoryDto);
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryDto categoryDto)
        {
            var response = await categoryService.UpdateAsync(categoryDto);
            return response.IsSuccessful ? Ok() : BadRequest(response);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await categoryService.DeleteAsync(id);
            return response.IsSuccessful ? Ok() : BadRequest(response);
        }
    }
}
