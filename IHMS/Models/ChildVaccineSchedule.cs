using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IHMS.Models
{
    public class ChildVaccineSchedule
    {
        [Key]
        public int RecordId { get; set; }

        public int ChildId { get; set; }
        [ForeignKey("ChildId")]
        public Child? Child { get; set; }

        public int VaccineId { get; set; }
        [ForeignKey("VaccineId")]
        public VaccineDetails? VaccineDetails { get; set; }

        public DateOnly DueDate { get; set; }
        public DateOnly? DateAdministered { get; set; }

        public string Status { get; set; } // Pending / Completed
        public string? Notes { get; set; }
    }


}
