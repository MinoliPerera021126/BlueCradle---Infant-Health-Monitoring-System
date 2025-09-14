using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IHMS.Models
{
    public class Session
    {
        [Key]
        public int SessionId { get; set; }

        public DateOnly ClinicDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public bool IsActive { get; set; }
    }

}
