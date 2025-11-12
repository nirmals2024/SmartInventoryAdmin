using System.ComponentModel.DataAnnotations;

namespace SmartInventory.Admin.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        public string Category { get; set; }

        [Range(1, 100000)]
        public decimal Price { get; set; }

        public int Stock { get; set; }
    }
}
