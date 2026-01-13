using Arkitektur.WebUI.DTOs.ProjectDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.WebUI.DTOS.CategoryDtos
{
    public record ResultCategoriesWithProjectDto
    (

            int Id,
        string CategoryName,
        IList<ProjectDto> Projects
        );
    
    
}
