using IHMS.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace IHMS.Dtos
{
    public class AppointmentDto
    {
        public int AppointmentId { get; set; }

        public int ChildId { get; set; }

        public int SessionId { get; set; }

        public string ChildName { get; set; }

        public string Purpose { get; set; }
    }
}
