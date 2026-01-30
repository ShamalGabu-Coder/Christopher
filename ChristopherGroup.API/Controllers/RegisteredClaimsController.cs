using ChristopherGroup.API.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class RegisteredClaimsController : ControllerBase
{
    [Authorize]
    [HttpGet("overview")]
    public IActionResult GetOverview()
    {
        var data = new RegisteredClaimsOverview
        {
            ClaimStatuses = new List<ClaimStatusRow>
            {
                new() { Status = "Matter set down for trial (Merits & Quantum)", InvoiceTotal = 123456.78M, OutstandingBalance = 123456.78M, NumberOfMatters = 12 },
                new() { Status = "Pleas Received", InvoiceTotal = 123456.78M, OutstandingBalance = 123456.78M, NumberOfMatters = 12 },
                new() { Status = "Postponed", InvoiceTotal = 123456.78M, OutstandingBalance = 123456.78M, NumberOfMatters = 12 }
            },
            ClaimStatusesTotalInvoice = 123456.78M,
            ClaimStatusesTotalOutstanding = 123456.78M,
            ClaimStatusesTotalMatters = 12,
            AgeAnalysis = new List<AgeAnalysisBar>
            {
                new() { Label = "0 to 30 Days", Value = 40 },
                new() { Label = "30 to 60 Days", Value = 10 },
                new() { Label = "60 to 90 Days", Value = 5 },
                new() { Label = "90+ Days", Value = 2 }
            },
            BridgingOutstanding = 1234567.89M,
            BridgingMonths = new[] { 3, 5, 10, 14 },
            ForeignClaimants = 3,
            DeceasedClaimants = 0,
            LegalStatuses = new List<LegalStatusBar>
            {
                new() { Label = "Application for Trial Date", Green = 5, Red = 2, Grey = 3 },
                new() { Label = "Application for Case Management", Green = 3, Red = 1, Grey = 2 },
                new() { Label = "Default Judgement", Green = 2, Red = 4, Grey = 1 },
                new() { Label = "Matter set down for trial", Green = 6, Red = 3, Grey = 2 },
                new() { Label = "Pleas Received", Green = 4, Red = 2, Grey = 2 },
                // ... add more as needed
            }
        };
        return Ok(data);
    }
}
