using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.TokenDtos;
using Arkitektur.Entity.Entitites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Services.JwtServices
{
    public interface IJwtService
    {
        Task<TokenResponseDto> GenerateTokenAsync(AppUser user);
    }
}
