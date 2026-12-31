using FinBean.Api.Models.AnxietySituations;
using FinBean.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinBean.Api.Controllers;

[Authorize]
[Route("[controller]/[action]")]
[ApiController]
public class AnxietySituationController : ControllerBase
{
    private readonly AnxietySituationService _anxietySituationService;
    
    public AnxietySituationController(AnxietySituationService anxietySituationService)
    {
        _anxietySituationService = anxietySituationService;
    }
    
    [HttpGet]
    [ProducesResponseType(typeof(ICollection<AnxietySituationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ICollection<AnxietySituationDto>>> GetAnxietySituations(
        CancellationToken cancellationToken)
    {
        var situations = await _anxietySituationService.GetAllAsync(cancellationToken);
        var situationDtos = situations.Select(AnxietySituationDto.FromAnxietySituation).ToList();
        return Ok(situationDtos);
    }
}