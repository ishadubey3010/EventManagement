using EventManagement.Application.Admin;
using EventManagement.Application.Common;
using EventManagement.Domain.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Identity;

public class UserAdminService(UserManager<ApplicationUser> users) : IUserAdminService
{
    public async Task<Result<string>> SetRoleAsync(SetRoleRequest request)
    {
        if (!Roles.All.Contains(request.Role))
            return Result<string>.Fail(ErrorKind.Validation,
                $"Role must be one of: {string.Join(", ", Roles.All)}.");

        var user = await users.FindByEmailAsync(request.Email);
        if (user is null)
            return Result<string>.Fail(ErrorKind.NotFound, "User not found.");

        var current = await users.GetRolesAsync(user);
        if (current.Count > 0)
        {
            var removed = await users.RemoveFromRolesAsync(user, current);
            if (!removed.Succeeded)
                return Result<string>.Fail(ErrorKind.Validation, "Could not update roles.");
        }

        var added = await users.AddToRoleAsync(user, request.Role);
        return added.Succeeded
            ? Result<string>.Ok($"{user.Email} is now {request.Role}.")
            : Result<string>.Fail(ErrorKind.Validation, "Could not assign role.");
    }

    public async Task<IReadOnlyList<UserDto>> ListUsersAsync()
    {
        var all = await users.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();
        var result = new List<UserDto>();
        foreach (var u in all)
        {
            var roles = (await users.GetRolesAsync(u)).ToList();
            result.Add(new UserDto(u.Id, u.Email ?? string.Empty, u.FullName, roles));
        }
        return result;
    }
}