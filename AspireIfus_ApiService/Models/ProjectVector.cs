using Microsoft.Extensions.VectorData;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspireIfus_ApiService.Models
{
    public class ProjectVector
    {
        [VectorStoreKey]
        public ulong Id { get; set; }
        [VectorStoreData]
        public string? ProjectName { get; set; }
        [VectorStoreData]
        public string? Location { get; set; }
        [VectorStoreData]
        public string? Developer { get; set; }
        [VectorStoreData]
        public string? ProjectType { get; set; }
        [VectorStoreData]
        public string? TotalProjectCost { get; set; }
        [VectorStoreData]
        public string? ProjectStage { get; set; }
        [VectorStoreData]
        public string? Timeline { get; set; }


        [NotMapped]
        //[VectorStoreRecordVector(384, DistanceFunction.CosineSimilarity)]
        //[VectorStoreVector(1536, DistanceFunction.CosineSimilarity)]
        [VectorStoreVector(Dimensions: 1536, DistanceFunction = DistanceFunction.CosineSimilarity)]
        public ReadOnlyMemory<float> Vector { get; set; }
    }
}
