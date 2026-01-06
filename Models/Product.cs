using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_SIXTEEN_CLOTHING.Models
{
    public class Product : Base.BaseEntity
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public string Description { get; set; }

        [NotMapped]
        public IFormFile Photo { get; set; }
    }
}
