using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.CategoryDtos;


namespace Arkitektur.Business.Services.CategoryServices
{
    public interface ICategoryService
    {
        Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync();
        Task<BaseResult<UpdateCategoryDto>> GetByIdAsync(int id);

        Task<BaseResult<object>> CreateAsync(CreateCategoryDto createAboutDto);
        Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto aboutDto);
        Task<BaseResult<object>> DeleteAsync(int id);
    }
}
