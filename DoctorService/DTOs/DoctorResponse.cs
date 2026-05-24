namespace DoctorService.DTOs
{
    public class DoctorResponse
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public int SpecialtyId { get; set; }

        public string SpecialtyName { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Room { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}