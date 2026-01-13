

namespace Arkitektur.Business.DTOS.ProjectDtos;

public record UpdateProjectDto(int Id,
    string? ImageUrl,
    string? Title,
    string? Item1,
    string? Item2,
    string? Item3,
    int CategoryId
    );

