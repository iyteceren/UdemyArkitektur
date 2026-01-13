using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.CategoryDtos;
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

namespace Arkitektur.Business.Services.CategoryServices
{
    public class CategoryService(IGenericRepository<Category> _repository,IUnitOfWork _unitOfWork,IValidator<Category> _validator) : ICategoryService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateCategoryDto categoryDto)
        {
           var category=categoryDto.Adapt<Category>();
            var validationResult= await _validator.ValidateAsync(category);
            if (!validationResult.IsValid)
            {
                 
                return BaseResult<object>.Fail(validationResult.Errors);
            }
            await _repository.CreateAsync(category);
            var result= await _unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success(category) : BaseResult<object>.Fail("Create Failed");
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
           var category= await _repository.GetByIdAsync(id);
            if (category is null)
            {
                return BaseResult<object>.Fail("Category Not Found");
            }
            _repository.Delete(category);
            var result= await _unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete Failed");
        }

        public async Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync()
        {
            var category=await _repository.GetAllAsync();
            var mappedResult=category.Adapt<List<ResultCategoryDto>>();
            return BaseResult<List<ResultCategoryDto>>.Success(mappedResult);
        }

        public async Task<BaseResult<UpdateCategoryDto>> GetByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category is null)
            {
                return BaseResult<UpdateCategoryDto>.Fail("Category Not Found");
            }
            var mappedResult = category.Adapt<UpdateCategoryDto>();
            return BaseResult<UpdateCategoryDto>.Success(mappedResult);


        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto categoryDto)
        {
            var category=categoryDto.Adapt<Category>();
            var validationResult= await _validator.ValidateAsync(category);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }
            _repository.Update(category);
            var result= await _unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update Failed");
        }
    }
}
