using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.TokenDtos;
using Arkitektur.Business.DTOS.UserDtos;
using Arkitektur.Business.Services.JwtServices;
using Arkitektur.Entity.Entitites;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> userManager;
        private readonly IJwtService jwtService;

        public UserService(UserManager<AppUser> userManager, IJwtService jwtService)
        {
            this.userManager = userManager;
            this.jwtService = jwtService;
        }

        public async Task<BaseResult<object>> CreateUserAsync(CreateUserDto userDto)
        {
            var user = userDto.Adapt<AppUser>();
            var result = await userManager.CreateAsync(user, userDto.Password);
            if (!result.Succeeded)
            {
                return BaseResult<object>.Fail(result.Errors);
            }
            return BaseResult<object>.Success(new { Message = "User Created" });
        }

        public async Task<BaseResult<List<ResultUserDto>>> GetAllUsersAsync()
        {
            var users=await userManager.Users.ToListAsync();
            var mappedUsers=users.Adapt<List<ResultUserDto>>();
            foreach (var user in users)
            {
                var userRoles = await userManager.GetRolesAsync(user);
                mappedUsers.Find(x=>x.Id==user.Id).Roles= userRoles;

            }
            return BaseResult<List<ResultUserDto>>.Success(mappedUsers);
        }

        public async Task<BaseResult<TokenResponseDto>> LoginAsync(LoginDto loginDto)
        {
            var user = await userManager.FindByEmailAsync(loginDto.Email);
            if (user is null)
            {
                return BaseResult<TokenResponseDto>.Fail("User not found");
            }
            var result = await userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!result)
            {
                return BaseResult<TokenResponseDto>.Fail("Invalid password");
            }
            var tokenResponse = await jwtService.GenerateTokenAsync(user);
            return BaseResult<TokenResponseDto>.Success(tokenResponse);
        }
    }
}
