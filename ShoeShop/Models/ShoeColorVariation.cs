namespace ShoeShop.Models
{
    public class ShoeColorVariation
    {
        public int Id { get; set; }
        public string Color { get; set; } = string.Empty;
        public int Quantity { get; set; }

        public int ShoeId { get; set; }
        public Shoe? Shoe { get; set; }
    }
}
