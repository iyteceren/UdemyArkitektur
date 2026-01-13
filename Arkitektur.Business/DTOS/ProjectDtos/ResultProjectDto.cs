using Arkitektur.Business.DTOS.CategoryDtos;
using Arkitektur.WebUI.DTOS;


namespace Arkitektur.WebUI.DTOS.ProjectDtos;

public record ResultProjectDto(
    int Id,
    string ImageUrl,
    string Title,
    string Item1,
    string Item2,
    string Item3,
    int CategoryId,
    ResultCategoryDto Category
);

