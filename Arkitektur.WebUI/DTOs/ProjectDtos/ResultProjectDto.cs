using Arkitektur.WebUI.DTOs.CategoryDtos;

namespace Arkitektur.WebUI.DTOs.ProjectDtos;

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

