using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record class GameDetailsDto
(
    int Id,
    [Required] string Name,
    [Required] int GenreId,
    [Required] decimal Price,
    DateOnly ReleaseDate
);
