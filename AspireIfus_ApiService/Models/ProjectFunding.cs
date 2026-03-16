namespace AspireIfus_ApiService.Models
{
    public record ProjectFunding
    {
        public int ProjectId { get; set; }
        public string? FundingNeeds { get; set; }
        public int EstimatedAllocation { get; set; }
    }
}
