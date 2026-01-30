public class ClaimStatusRow
{
    public string Status { get; set; }
    public decimal InvoiceTotal { get; set; }
    public decimal OutstandingBalance { get; set; }
    public int NumberOfMatters { get; set; }
}

public class AgeAnalysisBar
{
    public string Label { get; set; }
    public int Value { get; set; }
}

public class LegalStatusBar
{
    public string Label { get; set; }
    public int Green { get; set; }
    public int Red { get; set; }
    public int Grey { get; set; }
}

public class RegisteredClaimsOverview
{
    public List<ClaimStatusRow> ClaimStatuses { get; set; }
    public decimal ClaimStatusesTotalInvoice { get; set; }
    public decimal ClaimStatusesTotalOutstanding { get; set; }
    public int ClaimStatusesTotalMatters { get; set; }

    public List<AgeAnalysisBar> AgeAnalysis { get; set; }
    public decimal BridgingOutstanding { get; set; }
    public int[] BridgingMonths { get; set; } // e.g. [3, 5, 10, 14]
    public int ForeignClaimants { get; set; }
    public int DeceasedClaimants { get; set; }
    public List<LegalStatusBar> LegalStatuses { get; set; }
}
