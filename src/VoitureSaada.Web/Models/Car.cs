namespace VoitureSaada.Web.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string CollectionName { get; set; } = string.Empty;
    }
}
