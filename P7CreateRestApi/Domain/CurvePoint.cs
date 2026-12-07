using P7CreateRestApi.Repositories.Interface;
using System.ComponentModel.DataAnnotations;


namespace P7CreateRestApi.Domain
{
    public class CurvePoint :IEntity
    {
        // TODO: Map columns in data table CURVEPOINT with corresponding fields
        public int Id { get; set; }
        [Required]
        public byte? CurveId { get; set; }
        public DateTime? AsOfDate { get; set; }
        public double? Term { get; set; }
        public double? CurvePointValue { get; set; }
        public DateTime? CreationDate { get; set; }
    }
}