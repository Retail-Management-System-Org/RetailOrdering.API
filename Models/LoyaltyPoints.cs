namespace RetailOrdering.API.Models
{
    public class LoyaltyPoints
    {
        public int LoyaltyId { get; set; }
        public int UserId { get; set; }
        public int TotalPoints { get; set; } = 0;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public User User { get; set; } = null!;
    }
}
