using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.TokenDtos;
using Arkitektur.Business.DTOS.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Services.UserServices
{
    public interface IUserService
    {
        Task<BaseResult<object>> CreateUserAsync(CreateUserDto userDto);
        Task<BaseResult<TokenResponseDto>> LoginAsync(LoginDto loginDto);

        Task<BaseResult<List<ResultUserDto>>> GetAllUsersAsync();
    }
}
