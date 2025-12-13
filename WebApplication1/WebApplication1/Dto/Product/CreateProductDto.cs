using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dto.Product
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Product Name is required")]
        [StringLength( maximumLength:50,MinimumLength =2, ErrorMessage = "Product Name must be between 2 and 50 Characters")]
        public string Name { get; set; }
        public string? Sku { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
       
        
    }
}
