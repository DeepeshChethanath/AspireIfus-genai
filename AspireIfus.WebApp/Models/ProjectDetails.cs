namespace AspireIfus.WebApp.Models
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

        public List<ProjectFunding> FundingDetailsList =>
        string.IsNullOrEmpty(FundingDetails)
            ? new List<ProjectFunding>()
            : System.Text.Json.JsonSerializer.Deserialize<List<ProjectFunding>>(FundingDetails);
    }

    public class ProjectFunding
    {
        public int ProjectId { get; set; }
        public string? FundingNeeds { get; set; }
        public string? EstimatedAllocation { get; set; }
    }
}
