using FinBean.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinBean.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class HealthController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(200)]
    public IActionResult IsHealth()
    {
        return Ok();
    }

    [Authorize(Roles = AppRoles.User)]
    [HttpGet]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public IActionResult IsUser()
    {
        return Ok();
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public IActionResult IsAdmin()
    {
        return Ok();
    }
}