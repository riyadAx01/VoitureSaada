namespace VoitureSaada.Web.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string? PdfPath { get; set; }
        public string? VerificationLink { get; set; }
    }
}
