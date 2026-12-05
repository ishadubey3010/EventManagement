using EventManagement.Application.Admin;
using EventManagement.Application.Reports;
using EventManagement.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public class AdminController(IUserAdminService admin, IReportService reports) : ApiControllerBase
{
    [HttpGet("users")]
    public async Task<IActionResult> Users() => Ok(await admin.ListUsersAsync());

    [HttpPost("users/role")]
    public async Task<IActionResult> SetRole(SetRoleRequest request) =>
        FromResult(await admin.SetRoleAsync(request));

    [HttpGet("reports/summary")]
    public async Task<IActionResult> Summary() => Ok(await reports.GetSummaryAsync());
}