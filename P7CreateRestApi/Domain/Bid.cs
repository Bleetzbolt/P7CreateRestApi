
using P7CreateRestApi.Repositories.Interface;
using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.Domain
{
    public class Bid : IEntity
    {
        // TODO: Map columns in data table BID with corresponding fields
        public int Id { get; set; }
        [Required]
        public string Account { get; set; }
        [Required]
        public string? BidType { get; set; }
       
        [Range(0, Double.MaxValue)]
        public double? BidQuantity { get; set; }

        public double? AskQuantity { get; set; }

        public double? Value { get; set; }

        public double? Ask { get; set; }

        public string? Benchmark { get; set; }

        public DateTime? BidDate { get; set; }

        public string? Commentary { get; set; }

        public string? BidSecurity { get; set; }

        public string? BidStatus { get; set; }

        public string? Trader { get; set; }

        public string? Book { get; set; }

        public string? CreationName { get; set; }

        public DateTime? CreationDate { get; set; }
        public string? RevisionName { get; set; }

        public DateTime? RevisionDate { get; set; }

        public string? DealName { get; set; }

        public string? DealType { get; set; }

        public string? SourceListId { get; set; }

        public string? Side { get; set; }
    }
}