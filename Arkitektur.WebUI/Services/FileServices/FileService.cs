using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.FileDtos;
using Arkitektur.WebUI.Exceptions;
using System.Net.Http.Headers;
using System.Collections.Generic;

namespace Arkitektur.WebUI.Services.FileServices
{
    public class FileService(HttpClient _client) : IFileService
    {
        public Task<BaseResult<object>> DeleteFileAsync(string imageUrl)
        {
            throw new NotImplementedException();
        }

        public async Task<BaseResult<ResultFileDto>> UploadFileAsync(IFormFile file)
        {
            if (file is null || file.Length <= 0)
            {
                throw new ApiValidationException(new List<Error> { new Error { PropertyName = "file", ErrorMessage = "File is required" } });
            }

            var form = new MultipartFormDataContent();
            var streamContent = new StreamContent(file.OpenReadStream());
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            form.Add(streamContent, "file", file.FileName);

            var response = await _client.PostAsync("images", form);

            if (!response.IsSuccessStatusCode)
            {
                throw new ApiValidationException(new List<Error> { new Error { PropertyName = "file", ErrorMessage = "Dosya yüklenirken bir hata oluştu" } });
            }

            var result = await response.Content.ReadFromJsonAsync<BaseResult<ResultFileDto>>();
            return result ?? new BaseResult<ResultFileDto> { Data = null, Errors = new List<Error>(), IsSuccessful = false };
        }
    }
}