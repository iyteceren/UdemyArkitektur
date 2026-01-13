using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.WebUI.DTOS.ProjectDtos;

public record CreateProjectDto(
    string? ImageUrl,
    string? Title,
    string? Item1,
    string? Item2,
    string? Item3,
    int CategoryId
    );

