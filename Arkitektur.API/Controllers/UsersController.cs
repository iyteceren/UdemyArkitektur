using Arkitektur.Business.DTOS.TokenDtos;
using Arkitektur.Business.DTOS.UserDtos;
using Arkitektur.Business.Services.UserServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService userService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> CreateUser(CreateUserDto userDto)
        {
            var response = await userService.CreateUserAsync(userDto);
            return response.IsSuccessful ? Ok(response) : BadRequest(response);

        }
        [HttpPost("login")]
        public async Task<ActionResult<TokenResponseDto>> Login(LoginDto loginDto)
        {
            var response = await userService.LoginAsync(loginDto);
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
        [HttpGet]
        public async Task<ActionResult<List<ResultUserDto>>> GetAllUsers()
        {
            var response = await userService.GetAllUsersAsync();
            return response.IsSuccessful ? Ok(response) : BadRequest(response);
        }
    }
}
