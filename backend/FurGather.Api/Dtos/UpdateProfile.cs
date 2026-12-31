using System.ComponentModel.DataAnnotations;
using FurGather.Core.Models;

namespace FurGather.Api.Dtos;

public record UpdateProfile
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string DisplayName { get; init; } = string.Empty;

    public string Country {get; init; } = string.Empty;
    public string State {get; init; } = string.Empty;
    public string City {get; init; } = string.Empty;
    public string ProfilePictureUrl {get; init; } = string.Empty;

}


