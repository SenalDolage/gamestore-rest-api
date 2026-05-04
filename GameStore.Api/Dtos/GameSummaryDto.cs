using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record class GameSummaryDto(
    int Id,
    [Required] string Name,
    [Required] string Genre,
    [Required] decimal Price,
    DateOnly ReleaseDate
);