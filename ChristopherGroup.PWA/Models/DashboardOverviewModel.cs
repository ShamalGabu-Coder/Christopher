public class DashboardOverview
{
    public string GreenButtonLabel { get; set; }
    public decimal GreenButtonAmount { get; set; }
    public string BridgeLabel { get; set; }
    public decimal BridgeAmount { get; set; }
    public string RNYPLabel { get; set; }
    public decimal RNYPAmount { get; set; }
    public string TermsMessage { get; set; }
    public decimal TotalFacility { get; set; }
    public decimal FacilityAvailable { get; set; }
    public decimal FacilityUsed { get; set; }
    public int EANsApproved { get; set; }
    public int EANsBooked { get; set; }
    public decimal ActionNeededAmount { get; set; }
    public int DefaultJudgements { get; set; }
    public int DeceasedClaimants { get; set; }
    public int ForeignClaimants { get; set; }
}
