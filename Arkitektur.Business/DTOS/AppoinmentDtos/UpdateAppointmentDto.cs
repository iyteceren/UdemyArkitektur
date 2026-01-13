using Arkitektur.Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.DTOS.AppoinmentDtos
{
    public record UpdateAppointmentDto(int Id,
                                      string NameSurname,
                                      string Email,
                                      string PhoneNumber,
                                      DateTime AppointmentDate,
                                      string ServiceName, 
                                      string Message, 
                                      AppointmentStatus Status)
    {
       
    }
}
