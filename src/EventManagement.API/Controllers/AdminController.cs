using EventManagement.Application.Admin;
using EventManagement.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public class AdminController(IUserAdminService admin) : ApiControllerBase
{
    [HttpPost("users/role")]
    public async Task<IActionResult> SetRole(SetRoleRequest request) =>
        FromResult(await admin.SetRoleAsync(request));
}
