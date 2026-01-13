using Arkitektur.WebUI.Base;
using Arkitektur.WebUI.DTOs.AppointmentDtos;

namespace Arkitektur.WebUI.Services.AppointmentServices
{
    public interface IAppointmentService
    {
        Task<BaseResult<List<ResultAppointmentDto>>> GetAllAsync();
        Task<BaseResult<UpdateAppointmentDto>> GetByIdAsync(int id);
        Task<BaseResult<object>> CreateAsync(CreateAppointmentDto AppointmentDto);
        Task<BaseResult<object>> UpdateAsync(UpdateAppointmentDto AppointmentDto);
        Task<BaseResult<object>> DeleteAsync(int id);
    }
}
