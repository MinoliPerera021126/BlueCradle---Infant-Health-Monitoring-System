using System.ComponentModel.DataAnnotations;

namespace IHMS.Models
{
    public class VaccineDetails
    {
        [Key]
        public int VaccineId { get; set; }

        public string VaccineName { get; set; }
        public int RecommendedAgeValue { get; set; }
        public string RecommendedAgeUnit { get; set; }
        public string? Notes { get; set; }
    }
}
