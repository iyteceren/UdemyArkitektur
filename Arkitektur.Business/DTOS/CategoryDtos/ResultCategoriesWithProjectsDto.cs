using Arkitektur.Business.DTOs.ProjectDtos;

namespace Arkitektur.Business.DTOS.CategoryDtos
{
    public record ResultCategoriesWithProjectsDto
    (
        int Id,
        string CategoryName,
        IList<ProjectDto> Projects
    );
}