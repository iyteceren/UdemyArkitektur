using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.AboutDtos;
using Arkitektur.WebUI.Exceptions;
using Arkitektur.WebUI.Services.FileServices;

namespace Arkitektur.WebUI.Services.AboutServices
{
    public class AboutApiService(HttpClient _client, IFileService _fileService) : IAboutApiService
    {

        public async Task<BaseResult<object>> CreateAsync(CreateAboutDto aboutDto)
        {
            var imageResponse = await _fileService.UploadFileAsync(aboutDto.File);
            aboutDto.ImageUrl = imageResponse.Data.ImageUrl;
            var response =  await _client.PostAsJsonAsync("Abouts", aboutDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }


        public async Task<BaseResult<List<ResultAboutDto>>> GetAllAsync()
        {
            using var response = await _client.GetAsync("Abouts");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                // Sunucudan dönen hata içeriğini daha görünür hale getirmek için fırlatıyoruz.
                throw new Exception($"API returned {(int)response.StatusCode} {response.ReasonPhrase}: {body}");
            }

            var result = await response.Content.ReadFromJsonAsync<BaseResult<List<ResultAboutDto>>>();
            return result ?? new BaseResult<List<ResultAboutDto>> { Data = null, Errors = new List<Error>(), IsSuccessful = false };
        }

        public async Task<BaseResult<UpdateAboutDto>> GetByIdAsync(int id)
        {
            return await _client.GetFromJsonAsync<BaseResult<UpdateAboutDto>>("Abouts/" + id);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateAboutDto aboutDto)
        {
           if (aboutDto.File is not null)
            {
                await _fileService.DeleteFileAsync(aboutDto.ImageUrl);
                var imageResponse = await _fileService.UploadFileAsync(aboutDto.File);
                aboutDto.ImageUrl = imageResponse.Data.ImageUrl;
            }
            var response = await _client.PutAsJsonAsync("Abouts", aboutDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
            var about = await _client.GetFromJsonAsync<BaseResult<ResultAboutDto>>("Abouts/" + id);
            if (about?.Data?.ImageUrl is not null)
            {
                await _fileService.DeleteFileAsync(about.Data.ImageUrl);
            }
            var response = await _client.DeleteAsync("Abouts/" + id);
            var deleteResult = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return deleteResult ?? new BaseResult<object> { Data = null, Errors = new List<Error>(), IsSuccessful = false };
        }
    }
}
