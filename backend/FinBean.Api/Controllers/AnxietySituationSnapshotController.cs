using FinBean.Api.Models.AnxietySituationSnapshots;
using FinBean.Authentication;
using FinBean.Authentication.Services;
using FinBean.Core.Models.AnxietySituationSnapshot;
using FinBean.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinBean.Api.Controllers;

[Authorize]
[Route("[controller]/[action]")]
[ApiController]
public class AnxietySituationSnapshotController : ControllerBase
{
    private readonly AnxietySituationSnapshotService _anxietySituationSnapshotService;
    private readonly CurrentUserService _currentUserService;

    public AnxietySituationSnapshotController(CurrentUserService currentUserService,
        AnxietySituationSnapshotService anxietySituationSnapshotService)
    {
        _currentUserService = currentUserService;
        _anxietySituationSnapshotService = anxietySituationSnapshotService;
    }

    [HttpGet]
    [Route("admin")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ICollection<AnxietySituationSnapshotDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ICollection<AnxietySituationSnapshotDto>>> GetAnxietySituationSnapshots(
        CancellationToken cancellationToken)
    {
        var snapshots = await _anxietySituationSnapshotService.GetAnxietySituationSnapshotsAsync(cancellationToken);
        var snapshotDtos = snapshots.Select(AnxietySituationSnapshotDto.FromAnxietySituation).ToList();
        return Ok(snapshotDtos);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ICollection<AnxietySituationSnapshotDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ICollection<AnxietySituationSnapshotDto>>> GetMyAnxietySituationSnapshots(
        CancellationToken cancellationToken)
    {
        var snapshots =
            await _anxietySituationSnapshotService.GetAnxietySituationSnapshotsByUserIdAsync(_currentUserService.UserId,
                cancellationToken);
        var snapshotDtos = snapshots.Select(AnxietySituationSnapshotDto.FromAnxietySituation).ToList();
        return Ok(snapshotDtos);
    }

    [HttpGet]
    [Route("admin/{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(AnxietySituationSnapshotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AnxietySituationSnapshotDto>> GetAnxietySituationSnapshotById([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var snapshot =
            await _anxietySituationSnapshotService.GetAnxietySituationSnapshotByIdAsync(id, cancellationToken);
        var snapshotDto = AnxietySituationSnapshotDto.FromAnxietySituation(snapshot);
        return Ok(snapshotDto);
    }

    [HttpGet]
    [Route("{id:int}")]
    [ProducesResponseType(typeof(AnxietySituationSnapshotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AnxietySituationSnapshotDto>> GetMyAnxietySituationSnapshotById([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var input = new GetMyAnxietySituationSnapshotsByIdInput(_currentUserService.UserId, id);
        var snapshot =
            await _anxietySituationSnapshotService.GetMyAnxietySituationSnapshotByIdAsync(input, cancellationToken);
        var snapshotDto = AnxietySituationSnapshotDto.FromAnxietySituation(snapshot);
        return Ok(snapshotDto);
    }


    [HttpPost]
    [ProducesResponseType(typeof(AnxietySituationSnapshotDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AnxietySituationSnapshotDto>> CreateMyAnxietySituationSnapshot(
        [FromBody] CreateMyAnxietySituationSnapshotInputDto input,
        CancellationToken cancellationToken)
    {
        var createInput = input.ToCreateAnxietySituationSnapshotInput(_currentUserService.UserId);
        var createdSnapshot =
            await _anxietySituationSnapshotService.CreateSnapshotAsync(createInput, cancellationToken);
        var dto = AnxietySituationSnapshotDto.FromAnxietySituation(createdSnapshot);

        return CreatedAtAction(
            nameof(GetMyAnxietySituationSnapshotById),
            new { id = createdSnapshot.Id },
            dto);
    }

    [HttpPatch]
    [ProducesResponseType(typeof(AnxietySituationSnapshotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<AnxietySituationSnapshotDto> UpdateMyAnxietySituationSnapshot(
        [FromBody] UpdateMyAnxietySituationSnapshotInputDto input, CancellationToken cancellationToken)
    {
        var updateInput = input.ToUpdateMyAnxietySituationSnapshotInput(_currentUserService.UserId);
        var updatedSnapshot =
            await _anxietySituationSnapshotService.UpdateMySnapshotAsync(updateInput, cancellationToken);
        var dto = AnxietySituationSnapshotDto.FromAnxietySituation(updatedSnapshot);
        return dto;
    }

    [HttpPatch]
    [Route("admin")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(AnxietySituationSnapshotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<AnxietySituationSnapshotDto> UpdateAnxietySituationSnapshot(
        [FromBody] UpdateAnxietySituationSnapshotInputDto input, CancellationToken cancellationToken)
    {
        var updateInput = input.ToUpdateMyAnxietySituationSnapshotInput();
        var updatedSnapshot =
            await _anxietySituationSnapshotService.UpdateSnapshotAsync(updateInput, cancellationToken);
        var dto = AnxietySituationSnapshotDto.FromAnxietySituation(updatedSnapshot);
        return dto;
    }

    [HttpDelete]
    [Route("admin/{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteAnxietySituationSnapshot([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var deleteInput = new DeleteAnxietySituationSnapshotInput(id);
        await _anxietySituationSnapshotService.DeleteSnapshotAsync(deleteInput, cancellationToken);
        return new NoContentResult();
    }

    [HttpDelete]
    [Route("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMyAnxietySituationSnapshot([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var deleteInput = new DeleteMyAnxietySituationSnapshotInput(_currentUserService.UserId, id);
        await _anxietySituationSnapshotService.DeleteMySnapshotAsync(deleteInput, cancellationToken);
        return new NoContentResult();
    }
}