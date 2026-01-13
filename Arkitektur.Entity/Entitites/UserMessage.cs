using Arkitektur.Entity.Entitites.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Entity.Entitites
{
    public class UserMessage : BaseEntity
    {
        public string NameSurname { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string NMessageBody { get; set; }
        public bool IsRead { get; set; }
    }
}
