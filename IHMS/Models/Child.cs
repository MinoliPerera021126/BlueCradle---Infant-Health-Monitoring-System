using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IHMS.Models
{
    public class Child
    {
        [Key]
        public int ChildId { get; set; }

        public string FullName { get; set; }
        public DateOnly DOB { get; set; }
        public string Gender { get; set; }
        public string BirthCertNo { get; set; }
        public string PHMArea { get; set; }

        public int ParentId { get; set; }
        [ForeignKey("ParentId")]
        public Parent? Parent { get; set; }
    }
}
