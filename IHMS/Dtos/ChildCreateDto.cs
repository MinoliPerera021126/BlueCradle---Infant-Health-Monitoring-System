namespace IHMS.Dtos
{
    public class ChildCreateDto
    {
        public string FullName { get; set; }
        public DateOnly DOB { get; set; }
        public string Gender { get; set; }
        public string BirthCertNo { get; set; }
        public string PHMArea { get; set; }
        public int ParentId { get; set; }
    }
}
