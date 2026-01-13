using Arkitektur.Entity.Entitites.Common;
using Arkitektur.Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Entity.Entitites
{
    public class Appointment : BaseEntity
    {
        public string NameSurname { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string ServiceName { get; set; }
        public string Message { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}
