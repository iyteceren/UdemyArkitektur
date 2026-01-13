using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.ProjectDtos;
using Arkitektur.DataAccess.Repositories;
using Arkitektur.DataAccess.UOW;
using Arkitektur.Entity.Entitites;
using Arkitektur.WebUI.DTOS.ProjectDtos;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Services.ProjectServices
{
    public class ProjectService(IGenericRepository<Project> _repository, IUnitOfWork _unitOfWork, IValidator<Project> _validator) : IProjectService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateProjectDto ProjectDto)
        {
            var value = ProjectDto.Adapt<Project>();
            var validationResult = await _validator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }
            await _repository.CreateAsync(value);
            var result = await _unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success(value) : BaseResult<object>.Fail("Create Failed");
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
            var value = await _repository.GetByIdAsync(id);
            if (value is null)
            {
                return BaseResult<object>.Fail("Project Not Found");
            }

            _repository.Delete(value);
            var result = await _unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete Failed");
        }

        public async Task<BaseResult<List<ResultProjectDto>>> GetAllAsync()
        {
            var values = await _repository.GetAllAsync();
            var mappedValue = values.Adapt<List<ResultProjectDto>>();
            return BaseResult<List<ResultProjectDto>>.Success(mappedValue);
        }

        public async Task<BaseResult<ResultProjectDto>> GetByIdAsync(int id)
        {
            var value = await _repository.GetByIdAsync(id);
            if (value is null)
            {
                return BaseResult<ResultProjectDto>.Fail("Project Not Found");
            }
            var mappedValue = value.Adapt<ResultProjectDto>();
            return BaseResult<ResultProjectDto>.Success(mappedValue);
        }

        public async Task<BaseResult<List<ResultProjectDto>>> GetProjectsWithCategories()
        {
            var queryable = _repository.GetQueryable();
            var products=await queryable.Include(x => x.Category).ToListAsync();
            var mappedValue = products.Adapt<List<ResultProjectDto>>();
            return BaseResult<List<ResultProjectDto>>.Success(mappedValue);

        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateProjectDto ProjectDto)
        {
           var value = ProjectDto.Adapt<Project>();
            var validationResult = await _validator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }
            //var validationResult = await _validator.ValidateAsync(value);
            _repository.Update(value);
            var result = await _unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update Failed");
        }

      
    }
}
