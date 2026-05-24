namespace DoctorService.DTOs
{
    public class DoctorRequest
    {
        public string FullName { get; set; } = string.Empty;

        public int SpecialtyId { get; set; }

        public string Gender { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Room { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}