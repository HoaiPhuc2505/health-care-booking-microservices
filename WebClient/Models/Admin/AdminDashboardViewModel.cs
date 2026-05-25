namespace WebClient.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalSpecialties { get; set; }

        public int TotalDoctors { get; set; }

        public int TotalAppointments { get; set; }

        public int PendingAppointments { get; set; }

        public int ConfirmedAppointments { get; set; }

        public int CompletedAppointments { get; set; }

        public int CancelledAppointments { get; set; }
    }
}