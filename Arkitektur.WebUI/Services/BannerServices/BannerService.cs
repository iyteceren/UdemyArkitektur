using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.BannerDtos;
using Arkitektur.WebUI.Exceptions;

namespace Arkitektur.WebUI.Services.BannerServices
{
    public class BannerService(HttpClient _client) : IBannerService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateBannerDto BannerDto)
        {
            var response = await _client.PostAsJsonAsync("banners", BannerDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
            var response = await _client.DeleteAsync("banners/" + id);
            return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        }

        public async Task<BaseResult<List<ResultBannerDto>>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<BaseResult<List<ResultBannerDto>>>("banners");
        }



        public async Task<BaseResult<ResultBannerDto>> GetByIdAsync(int id)
        {
            return await _client.GetFromJsonAsync<BaseResult<ResultBannerDto>>($"banners/{id}");
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateBannerDto BannerDto)
        {
            var response = await _client.PutAsJsonAsync("banners", BannerDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }
    }
}
