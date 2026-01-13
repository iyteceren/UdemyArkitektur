using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.ProjectDtos;
using Arkitektur.WebUI.DTOS.ProjectDtos;
using Arkitektur.WebUI.Exceptions;

namespace Arkitektur.WebUI.Services.ProjectServices
{
    public class ProjectService(HttpClient _client) : IProjectService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateProjectDto projectDto)
        {
            var response = await _client.PostAsJsonAsync("projects", projectDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
            var response = await _client.DeleteAsync("projects/" + id);
            return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        }

        public async Task<BaseResult<List<ResultProjectDto>>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<BaseResult<List<ResultProjectDto>>>("projects");
        }

        public async Task<BaseResult<UpdateProjectDto>> GetByIdAsync(int id)
        {
            return await _client.GetFromJsonAsync<BaseResult<UpdateProjectDto>>("projects/" + id);
        }

        //public async Task<BaseResult<List<ResultProjectDto>>> GetProjectsWithCategoriesAsync()
        //{
        //    return await _client.GetFromJsonAsync<BaseResult<List<ResultProjectDto>>>("projects/WithCategories");
        //}

        public async Task<BaseResult<object>> UpdateAsync(UpdateProjectDto projectDto)
        {
            var response = await _client.PutAsJsonAsync("projects", projectDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }
    }
}
