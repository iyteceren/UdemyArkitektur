using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.AboutDtos;
using Arkitektur.DataAccess.Repositories;
using Arkitektur.DataAccess.UOW;
using Arkitektur.Entity.Entitites;
using FluentValidation;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Services.AboutServices
{
    public class AboutService(IGenericRepository<About> aboutRepository,IValidator<About> _validator, IUnitOfWork unitOfWork) : IAboutService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateAboutDto aboutDto)
        {
            var about = aboutDto.Adapt<About>();
            await aboutRepository.CreateAsync(about);
            var result = await unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success(about) : BaseResult<object>.Fail("Create Failed");
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
            var about = await aboutRepository.GetByIdAsync(id);
            if (about is null)
            {
                return BaseResult<object>.Fail(" About Not Found");
            }

            aboutRepository.Delete(about);
            var result = await unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete Failed");
        }

        public async Task<BaseResult<List<ResultAboutDto>>> GetAllAsync()
        {
            var abouts = await aboutRepository.GetAllAsync();
            var mappedValue = abouts.Adapt<List<ResultAboutDto>>();
            return BaseResult<List<ResultAboutDto>>.Success(mappedValue);
        }

        public async Task<BaseResult<ResultAboutDto>> GetByIdAsync(int id)
        {
            var About = await aboutRepository.GetByIdAsync(id);
            if (About is null)
            {
                return BaseResult<ResultAboutDto>.Fail(" About   Not Found");
            }
            var mappedValue = About.Adapt<ResultAboutDto>();
            await unitOfWork.SaveChangesAsync();
            return BaseResult<ResultAboutDto>.Success(mappedValue);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateAboutDto aboutDto)
        {
            var value = aboutDto.Adapt<About>();
            var validationResult = await _validator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }
            aboutRepository.Update(value);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update Failed");
        }
    }
}
