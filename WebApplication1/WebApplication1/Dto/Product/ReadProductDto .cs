namespace WebApplication1.Dto.Product
{
    public class ReadProuctductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Sku { get; set; }
        public decimal Price { get; set; }
        public CategoryDto Category { get; set; }
       
    }
}
