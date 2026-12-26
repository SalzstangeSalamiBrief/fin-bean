using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[Route("[controller]/[action]")]
public class AnxietySituationSnapshotController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public void GetMyAnxietySituationSnapshot()
    {
        
    }   
    
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public void CreateMyAnxietySituationSnapshot(){}
    
    [HttpPatch]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public void UpdateMyAnxietySituationSnapshot(){}
    
    [HttpDelete]
     [ProducesResponseType(StatusCodes.Status200OK)]
    public void DeleteMyAnxietySituationSnapshot(){}
}