namespace AspireIfus_ApiService.Models
{
    public record ProjectDetails
    {
        public int Id { get; set; }
        public string? ProjectName { get; set; }
        public string? Location { get; set; }
        public string? Developer { get; set; }
        public string? ProjectType { get; set; }
        public string? TotalProjectCost { get; set; }
        public string? ProjectStage { get; set; }
        public string? Timeline { get; set; }
        public string? FundingDetails { get; set; }
    }
}
