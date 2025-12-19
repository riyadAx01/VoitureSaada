using System;

namespace VoitureSaada.Monitoring.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }
        public string Status { get; set; } = "Available";
        public int? CollectionId { get; set; }
        public string? CollectionName { get; set; }
        public string? ImagePath { get; set; }

        // Helper property for UI display
        public string FullName => $"{Brand} {Model}";
    }
}
