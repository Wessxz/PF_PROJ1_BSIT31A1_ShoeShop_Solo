using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ShoeShop.Models
{
    public class Shoe
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Brand { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        // FK to Supplier (optional)
        public int? SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public Supplier? Supplier { get; set; }

        public List<ShoeColorVariation>? ColorVariations { get; set; }
    }
}
