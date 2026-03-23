namespace Hospital.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Data { get; set; } = DateTime.Now;

       public int UserId { get; set; }
        public User Users { get; set; } = null!;

        public int doctorId { get; set; }
        public Doctor doctor{ get; set; } = null!;

    }
}
