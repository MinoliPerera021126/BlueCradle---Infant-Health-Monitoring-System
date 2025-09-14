using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IHMS.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        public int ChildId { get; set; }

        [ForeignKey("ChildId")]
        public Child? Child { get; set; }

        public int SessionId { get; set; }

        [ForeignKey("SessionId")]
        public Session? Session { get; set; }

        //public string ChildName { get; set; }

        public string Purpose { get; set; }  // "Vaccination", "Medical Check-Ups", or "All"
    }

}
