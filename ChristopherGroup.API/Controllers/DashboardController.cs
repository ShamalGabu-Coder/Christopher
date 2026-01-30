using ChristopherGroup.API.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{
    [Authorize]
    [HttpGet("overview")]
    public IActionResult GetOverview()
    {
        var data = new DashboardOverview
        {
            GreenButtonLabel = "Green Button",
            GreenButtonAmount = 900000,
            BridgeLabel = "Bridge",
            BridgeAmount = 1500000,
            RNYPLabel = "RNYP",
            RNYPAmount = 700000,
            TermsMessage = "Your terms allow 36 months with no payments or interest once an expected payment is added.",
            TotalFacility = 5000000,
            FacilityAvailable = 2000000,
            FacilityUsed = 3000000,
            EANsApproved = 72,
            EANsBooked = 112,
            ActionNeededAmount = 5000000,
            DefaultJudgements = 3,
            DeceasedClaimants = 0,
            ForeignClaimants = 13
        };
        return Ok(data);
    }
}