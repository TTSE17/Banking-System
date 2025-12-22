using System.Security.Claims;
using App.Consts;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers;

[ApiController]
public class BaseController : ControllerBase
{
    protected int? UserId
    {
        get
        {
            if (User.Identity?.IsAuthenticated != true)
                return null;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(userId, out var id) ? id : null;
        }
    }

    protected bool IsAdmin()
    {
        // var roles = User.FindFirstValue(ClaimTypes.Role);
        // return roles != null && roles.Contains(Roles.Admin);

        return User.IsInRole(Roles.Admin);
    }
}