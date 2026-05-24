namespace AppointmentService.DTOs
{
    public class AppointmentRequest
    {
        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public DateOnly AppointmentDate { get; set; }

        public TimeOnly AppointmentTime { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}