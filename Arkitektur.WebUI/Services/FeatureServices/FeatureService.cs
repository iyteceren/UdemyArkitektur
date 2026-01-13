using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.FeatureDtos;
using Arkitektur.WebUI.Exceptions;
using Arkitektur.WebUI.Services.FileServices;

namespace Arkitektur.WebUI.Services.FeatureServices
{
    public class FeatureService(HttpClient _client,IFileService _fileService) : IFeatureService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateFeatureDto FeatureDto)
        {
            var response = await _client.PostAsJsonAsync("Features", FeatureDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
            var response = await _client.DeleteAsync("Features/" + id);
            return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        }

        public async Task<BaseResult<List<ResultFeatureDto>>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<BaseResult<List<ResultFeatureDto>>>("Features");
        }

        public async Task<BaseResult<UpdateFeatureDto>> GetByIdAsync(int id)
        {
            return await _client.GetFromJsonAsync<BaseResult<UpdateFeatureDto>>("Features/" + id);
        }

        //public async Task<BaseResult<List<ResultFeatureDto>>> GetFeaturesWithCategoriesAsync()
        //{
        //    return await _client.GetFromJsonAsync<BaseResult<List<ResultFeatureDto>>>("Features/WithCategories");
        //}

        public async Task<BaseResult<object>> UpdateAsync(UpdateFeatureDto FeatureDto)
        {
            var response = await _client.PutAsJsonAsync("Features", FeatureDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }
    }
}

