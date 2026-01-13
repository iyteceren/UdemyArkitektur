using Arkitektur.Business.DTOS.ChooseDtos;
using Arkitektur.Business.Services.ChooseServices;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ChoosesController : ControllerBase
{
    private readonly IChooseService _chooseService;

    public ChoosesController(IChooseService chooseService)
    {
        _chooseService = chooseService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ResultChooseDto>>> GetAll()
    {
        var response = await _chooseService.GetAllAsync();
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResultChooseDto>> GetById(int id)
    {
        var response = await _chooseService.GetByIdAsync(id);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateChooseDto chooseDto)
    {
        var response = await _chooseService.CreateAsync(chooseDto);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateChooseDto chooseDto)
    {
        var response = await _chooseService.UpdateAsync(chooseDto);
        return response.IsSuccessful ? Ok() : BadRequest(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _chooseService.DeleteAsync(id);
        return response.IsSuccessful ? Ok() : BadRequest(response);
    }
}
