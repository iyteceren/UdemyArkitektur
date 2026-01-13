using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.AboutDtos;

namespace Arkitektur.WebUI.Services.AboutServices
{
    public interface IAboutApiService
    {
        Task<BaseResult<List<ResultAboutDto>>> GetAllAsync();
        Task<BaseResult<UpdateAboutDto>> GetByIdAsync(int id);
        Task<BaseResult<object>> CreateAsync(CreateAboutDto AboutDto);
        Task<BaseResult<object>> UpdateAsync(UpdateAboutDto AboutDto);
        Task<BaseResult<object>> DeleteAsync(int id);
    }
}
