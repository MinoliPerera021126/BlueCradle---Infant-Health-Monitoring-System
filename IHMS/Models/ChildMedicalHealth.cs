using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IHMS.Models
{
    public class ChildMedicalHealth
    {
        [Key]
        public int HealthRecordId { get; set; }

        public int ChildId { get; set; }

        [ForeignKey("ChildId")]
        public Child? Child { get; set; }

        public DateOnly Date { get; set; }

        public double Weight { get; set; } // kg

        public double Height { get; set; } // cm

        public double HeadCircumference { get; set; } // cm

        public string? Notes { get; set; }

        public int UpdatedBy { get; set; } // midwife name or id (optional)
    }

}
