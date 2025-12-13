using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Authorization;
using WebApplication1.Data;
using WebApplication1.Dto;
using WebApplication1.Dto.Product;
using WebApplication1.Entity;
using WebApplication1.Filters;

     

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route ("[controller]") ]
    [LogSensitiveAction]
    [Authorize]

    public class ProductsController:ControllerBase
    {
        private readonly AppDbContext dbcontext;
        private readonly ILogger<ProductsController> _logger;
    
        public ProductsController(AppDbContext _dbcontext,ILogger<ProductsController> logger)
        {
            dbcontext = _dbcontext;
            _logger = logger;
            
        }


        [HttpGet]
        [Route("")]
        // [AllowAnonymous]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllProducts() 
        {
            var products = await dbcontext.Products
                                .AsNoTracking()
                                
                                .Select(P=>new ReadProuctductDto
                                { 
                                      Id=P.Id,
                                      Name=P.Name,
                                       Sku=P.Sku,
                                        Price=P.Price,
                                       
                                        
                                       
                                        Category=new CategoryDto 
                                        { 
                                            Id=P.Category.Id,
                                            CategoryName =P.Category.CategoryName
                                        },
                                        
                                      
                                       

                                }).ToListAsync();





            return Ok(products);
        }


        [HttpGet]
        [Route("{key}")]
        [Authorize(Roles ="Customer")]
        public async Task<ActionResult<Product>> GetById([FromRoute(Name ="key")] int id) 
        {

            var userName=User.Identity.Name;
            var userId=((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _logger.LogDebug("Getting product by id: {ProductId}", id);
            var product = await dbcontext.Products
                    .FindAsync(id);
            if (product is null)
            {
                _logger.LogWarning("[Product with id: {ProductId} not found]!!!!", id);
                return NotFound(new { message = $"Product with Id :{id} Not found" });
            }

         

            return Ok(product);
        }



        //[HttpGet("{productName:alpha}")]
        [HttpGet]
        [Route("ByName/{productName}")]
        [CheckPermission(Permission.Read)]
        public async Task<ActionResult<Product>> GetByName(string productName)
        {
            var product = await dbcontext.Products.AsNoTracking()
                         .Where(p => p.Name.Contains(productName))
                         .FirstOrDefaultAsync();


            if (product is null)
            {
                return NotFound(new { message = $"Product with Name :{productName} Not found" });
            }

          
            return Ok(product);
        }

        [HttpPost]
        [Route("")]
        [CheckPermission(Permission.Create)]
        public async Task<ActionResult> CreateProduct([FromBody] CreateProductDto productDto) 
        {
          
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

           

            var product= new Product
            {
                Name = productDto.Name,
                Sku = productDto.Sku,
                Price = productDto.Price,
                CategoryId = productDto.CategoryId,
                
            };
           
            dbcontext.Products.Add(product);
            await dbcontext.SaveChangesAsync();

          //  Response.Headers.Add("productID",product.Id.ToString());
            return Created();
        }

        [HttpPut]
        [Route("{id}")]
        [CheckPermission(Permission.Update)]
        public async Task<ActionResult> UpdateProduct(int id, CreateProductDto productDto) 
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var oldProduct = await dbcontext.Products.FindAsync(id);

            if (oldProduct is null)
                return NotFound(new { message = "Product not found" });

            oldProduct.Name = productDto.Name;
            oldProduct.Sku = productDto.Sku;
            oldProduct.Price = productDto.Price;
            oldProduct.CategoryId = productDto.CategoryId;

            await dbcontext.SaveChangesAsync();
            return NoContent();

        }

        [HttpDelete]
        [Route("{id}")]
        [CheckPermission(Permission.Delete)]
        public async Task<ActionResult> DeleteProduct(int id) 
        {
            var existingProduct = await dbcontext.Products.FindAsync(id);
            
            if (existingProduct is null)
                return NotFound();

            dbcontext.Products.Remove(existingProduct);
            await dbcontext.SaveChangesAsync();

            return  NoContent() ;
        
        }


        [HttpGet]
        [Route("GetProductsByCategory/{categoryId}")]
        [CheckPermission(Permission.Read)]
        public async Task<ActionResult<ReadProuctductDto>> GetAllByCategory([FromRoute] int categoryId) 
        {

            var products = await dbcontext.Products.AsNoTracking()
                          .Where(p => p.CategoryId == categoryId)
                          .Select(product => new ReadProuctductDto
                          { 
                             Id=product.Id,
                             Name=product.Name,
                              Price=product.Price,
                            
                              Category = new CategoryDto
                              {
                                  Id=product.CategoryId,
                               CategoryName=product.Category.CategoryName

                              }
                          
                          }).ToListAsync();

          
            return Ok(products);
        
        }
    }
}
