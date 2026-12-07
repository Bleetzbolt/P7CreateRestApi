using P7CreateRestApi.Repositories.Interface;
using System.ComponentModel.DataAnnotations;


namespace P7CreateRestApi.Domain
{
    public class Rating : IEntity
    {
        // TODO: Map columns in data table RATING with corresponding fields
        public int Id { get; set; }
        [Required]
        public string MoodysRating { get; set; }
        public string SandPRating { get; set; }
        public string FitchRating { get; set; }
        public byte? OrderNumber { get; set; }

    }
}