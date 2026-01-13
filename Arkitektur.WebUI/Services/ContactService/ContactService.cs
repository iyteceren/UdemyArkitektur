using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.ContactDtos;
using Arkitektur.WebUI.Exceptions;

namespace Arkitektur.WebUI.Services.ContactService
{
    public class ContactService(HttpClient _client) : IContactService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateContactDto contactDto)
        {
            var response = await _client.PostAsJsonAsync("categories", contactDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
            var response = await _client.DeleteAsync("categories/" + id);
            return await response.Content.ReadFromJsonAsync<BaseResult<object>>();
        }

        public async Task<BaseResult<List<ResultContactDto>>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<BaseResult<List<ResultContactDto>>>("contacts");
        }



        public async Task<BaseResult<ResultContactDto>> GetByIdAsync(int id)
        {
            return await _client.GetFromJsonAsync<BaseResult<ResultContactDto>>($"contacts/{id}");
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateContactDto ContactDto)
        {
            var response = await _client.PutAsJsonAsync("categories", ContactDto);
            var result = await response.Content.ReadFromJsonAsync<BaseResult<object>>();
            return result.IsFailure ? throw new ApiValidationException(result.Errors) : result;
        }
    }
}
