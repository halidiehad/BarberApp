namespace BarberApp.API.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int BarberId { get; set; }
        public Barber Barber { get; set; } = null!;
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string ServiceType { get; set; } = string.Empty;
    }
}
