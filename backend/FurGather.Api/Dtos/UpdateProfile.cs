using System.ComponentModel.DataAnnotations;
using FurGather.Api.Models;

namespace FurGather.Api.Dtos;

public record UpdateProfile
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string DisplayName { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    public string Country {get; init; } = string.Empty;
    public string State {get; init; } = string.Empty;
    public string City {get; init; } = string.Empty;
    public string ProfilePictureUrl {get; init; } = string.Empty;
    public UserRole Role {get; init; } = UserRole.User;

}


