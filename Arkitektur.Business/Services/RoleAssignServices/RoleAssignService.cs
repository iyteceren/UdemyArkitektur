using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.RoleAssignDtos;
using Arkitektur.Entity.Entitites;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Services.RoleAssignServices
{
    public class RoleAssignService(UserManager<AppUser> _userManager,RoleManager<AppRole> _roleManager) : IRoleAssignService
    {
        public async Task<BaseResult<object>> AssignRoleAsync(List<AssignRoleDto> assignRoleDtos)
        {
            var userId = assignRoleDtos.Select(x=>x.UserId).FirstOrDefault();
            var user =  await _userManager.FindByIdAsync(userId.ToString());
            foreach (var assignRoleDto in assignRoleDtos)
            {
                if (assignRoleDto.RoleExist)
                {
                    await _userManager.AddToRoleAsync(user, assignRoleDto.RoleName);
                }
               
                
                    await _userManager.RemoveFromRoleAsync(user, assignRoleDto.RoleName);
                
            }
            return BaseResult<object>.Success(new {Message="Role Assign Successfully" });
        }

        public async Task<BaseResult<List<AssignRoleDto>>> GetUserForRoleAssignAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user is null)
            {
                return BaseResult<List<AssignRoleDto>>.Fail("User not found");
            }
            var roles = await _roleManager.Roles.ToListAsync();
            var userRoles = await _userManager.GetRolesAsync(user);
            var roleAssignments = new List<AssignRoleDto>();
            foreach (var role in roles)
            {
                var assignRoleDto = new AssignRoleDto
                {
                    UserId = user.Id,
                    FullName=user.FirstName+ " " + user.LastName,
                    RoleId = role.Id,
                    RoleName = role.Name,
                    RoleExist = userRoles.Contains(role.Name)
                };
                roleAssignments.Add(assignRoleDto);
            }
            return BaseResult<List<AssignRoleDto>>.Success(roleAssignments);
        }
    }
}
