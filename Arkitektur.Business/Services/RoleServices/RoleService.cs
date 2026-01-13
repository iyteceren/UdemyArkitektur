using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.RoleDtos;
using Arkitektur.Entity.Entitites;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Services.RoleServices
{
    public class RoleService(RoleManager<AppRole> roleManager) : IRoleService
    {
        public async Task<BaseResult<object>> CreateRole(CreateRoleDto roleDto)
        {
            var role = roleDto.Adapt<AppRole>();
            var result = await roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                return BaseResult<object>.Fail(result.Errors);
            }
            return BaseResult<object>.Success(new { Message = "Role Created" });
        }

        public async Task<BaseResult<List<ResultRoleDto>>> GetAllRolesAsync()
        {
            var roles = await roleManager.Roles.ToListAsync();
            var mappedResult = roles.Adapt<List<ResultRoleDto>>();
            return BaseResult<List<ResultRoleDto>>.Success(mappedResult);
        }
    }
}
