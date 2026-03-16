namespace AspireIfus_ApiService.Models
{
    public record Investor
    {
        public int Id { get; set; }
        public string? InvestorName { get; set; }
        public string? TargetRegions { get; set; }
        public string? PreferredProjectType { get; set; }
        public string? TotalInvestmentBudget { get; set; }
        public string? TargetProjectStage { get; set; }
        public string? TimelineRequirements { get; set; }
    }
}
