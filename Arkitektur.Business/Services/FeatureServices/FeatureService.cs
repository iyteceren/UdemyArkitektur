using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.FeatureDtos;
using Arkitektur.Business.DTOS.FeatureDtos;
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

namespace Arkitektur.Business.Services.FeatureServices
{
    public class FeatureService(IGenericRepository<Feature> _repository,IUnitOfWork _unitOfWork,IValidator<Feature> _validator) : IFeatureService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateFeatureDto featureDto)
        {
            var value = featureDto.Adapt<Feature>();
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
                return BaseResult<object>.Fail("Feature Not Found");
            }

            _repository.Delete(value);
            var result = await _unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete Failed");
        }

        public async Task<BaseResult<List<ResultFeatureDto>>> GetAllAsync()
        {
            var values = await _repository.GetAllAsync();
            var mappedValue = values.Adapt<List<ResultFeatureDto>>();
            return BaseResult<List<ResultFeatureDto>>.Success(mappedValue);
        }

        public async Task<BaseResult<ResultFeatureDto>> GetByIdAsync(int id)
        {
            var value = await _repository.GetByIdAsync(id);
            if (value is null)
            {
                return BaseResult<ResultFeatureDto>.Fail("Feature Not Found");
            }
            var mappedValue = value.Adapt<ResultFeatureDto>();
            //await unitOfWork.SaveChangesAsync();
            return BaseResult<ResultFeatureDto>.Success(mappedValue);

        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateFeatureDto featureDto)
        {
            var value = featureDto.Adapt<Feature>();
            var validationResult = await _validator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }
            _repository.Update(value);
            var result = await _unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update Failed");
        }
    }
}
