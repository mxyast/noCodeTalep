using System.ComponentModel.DataAnnotations;

namespace NoCodeRequests.Application.DTOs.Auth;

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);