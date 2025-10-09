namespace ShoeShop.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }  // ✅ Add this line!

        // Navigation (optional)
        public ICollection<Shoe>? Shoes { get; set; }
    }
}
