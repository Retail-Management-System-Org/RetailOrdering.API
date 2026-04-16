namespace RetailOrdering.API.Models
{
    public class PackagingType
    {
        public int PackagingId { get; set; }
        public string PackagingName { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
