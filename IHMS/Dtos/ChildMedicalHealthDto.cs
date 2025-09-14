using IHMS.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace IHMS.Dtos
{
    public class ChildMedicalHealthDto
    {
        public int HealthRecordId { get; set; }

        public int ChildId { get; set; }

        public DateOnly Date { get; set; }

        public double Weight { get; set; } // kg

        public double Height { get; set; } // cm

        public double HeadCircumference { get; set; } // cm

        public string? Notes { get; set; }

        public int UpdatedBy { get; set; }
    }
}
