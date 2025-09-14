namespace IHMS.Dtos
{
    public class AppointmentUpdateDto
    {
        // Vaccination fields
        public int ChildId { get; set; }
        public int VaccineId { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly? GivenDate { get; set; }
        public string VaccineStatus { get; set; }
        public string VaccineNotes { get; set; }

        // Add this property to identify the vaccine schedule record to update
        public int ScheduleId { get; set; }

        // Medical fields
        public DateOnly MedicalDate { get; set; }
        public double Weight { get; set; }
        public double Height { get; set; }
        public double HeadCircumference { get; set; }
        public string MedicalNotes { get; set; }

        public int UpdatedBy { get; set; }
    }
}
