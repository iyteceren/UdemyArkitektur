using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.AppoinmentDtos;

using Arkitektur.DataAccess.Repositories;
using Arkitektur.DataAccess.UOW;
using Arkitektur.Entity.Entitites;
using FluentValidation;
using Mapster;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Services.AppointmentServices
{
    public class AppointmentService(IGenericRepository<Appointment> _repository,IUnitOfWork unitOfWork,IValidator<Appointment> _validator) : IAppointmentService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateAppointmentDto appointmentdto)
        {
            var appointment=appointmentdto.Adapt<Appointment>();
            var validationResult= await _validator.ValidateAsync(appointment);
            if (!validationResult.IsValid)
            {
  
                return BaseResult<object>.Fail(validationResult.Errors);
            }
            await _repository.CreateAsync(appointment);
            var result=await unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success(appointment) : BaseResult<object>.Fail("Create Failed");
        }

        public async Task<BaseResult<object>> DeleteAsync(int id)
        {
           var appointment= await _repository.GetByIdAsync(id);
            if (appointment is null)
            {
                return BaseResult<object>.Fail("Appointment Not Found");
            }
            _repository.Delete(appointment);
            var result=await unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete Failed");
        }

        public async Task<BaseResult<List<ResultAppointmentDto>>> GetAllAsync()
        {
            var appointments= await _repository.GetAllAsync();
            var mappedResult=appointments.Adapt<List<ResultAppointmentDto>>();
            return BaseResult<List<ResultAppointmentDto>>.Success(mappedResult);
        }

        public async Task<BaseResult<ResultAppointmentDto>> GetByIdAsync(int id)
        {
            var appointment= await _repository.GetByIdAsync(id);
            if (appointment is null)
            {
                return BaseResult<ResultAppointmentDto>.Fail("Appointment Not Found");
            }
            var mappedResult=appointment.Adapt<ResultAppointmentDto>();
            return BaseResult<ResultAppointmentDto>.Success(mappedResult);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateAppointmentDto appointmentdto)
        {
          var appointment= appointmentdto.Adapt<Appointment>();
           var validationResult= await _validator.ValidateAsync(appointment);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }
            _repository.Update(appointment);
            var result=await unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success(appointment) : BaseResult<object>.Fail("Update Failed");

        }
    }
}
