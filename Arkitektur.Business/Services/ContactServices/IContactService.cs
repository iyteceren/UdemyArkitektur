using Arkitektur.Business.Base;
using Arkitektur.Business.DTOS.ContactDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Services.ContactServices
{
    public interface IContactService
    {
        Task<BaseResult<List<ResultContactDto>>> GetAllAsync();
        Task<BaseResult<ResultContactDto>> GetByIdAsync(int id);

        Task<BaseResult<object>> CreateAsync(CreateContactDto createContactDto);
        Task<BaseResult<object>> UpdateAsync(UpdateContactDto contactDto);
        Task<BaseResult<object>> DeleteAsync(int id);
    }
}
