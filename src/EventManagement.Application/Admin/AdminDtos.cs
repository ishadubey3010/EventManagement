using System.ComponentModel.DataAnnotations;
using EventManagement.Application.Common;

namespace EventManagement.Application.Admin;

public record SetRoleRequest(
    [Required, EmailAddress] string Email,
    [Required] string Role);

public record UserDto(string Id, string Email, string FullName, IReadOnlyList<string> Roles);

public interface IUserAdminService
{
    Task<Result<string>> SetRoleAsync(SetRoleRequest request);
    Task<IReadOnlyList<UserDto>> ListUsersAsync();
}