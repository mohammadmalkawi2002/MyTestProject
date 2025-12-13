
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dto;
using WebApplication1.Entity;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route ("[controller]")]
    public class CategoriesController:ControllerBase
    {
        private readonly AppDbContext dbcontext;
     
        public CategoriesController(AppDbContext _dbcontext)
        {
            dbcontext = _dbcontext;
            
        }

        [HttpGet]
        [Route("")]
        public async Task<ActionResult<IEnumerable<Category>>> GetAllCategories() 
        {
            var categories =  await dbcontext.Categories
                                .AsNoTracking()
                                .Select(category=> new CategoryDto 
                                { 
                                    Id = category.Id,
                                    CategoryName = category.CategoryName,
                                    Description = category.Description
                                }).ToListAsync();
            return Ok(categories);
        }

        [HttpGet]
        [Route("{id}")]

        public async Task<ActionResult<Category>> GetById(int id) 
        {
            var Category = await dbcontext.Categories
                                      .FindAsync(id);

          if(Category is null) 
            {

                return NotFound();
            }

            var categoryDto = new CategoryDto
            {
                Id = Category.Id,
                CategoryName = Category.CategoryName,
                Description = Category.Description
            };
            return Ok(categoryDto);
        }



        [HttpPost]
        [Route("")]
        public async Task<ActionResult> CreateCategory(CreateCategoryDto categoryDto) 
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var category = new Category
            {
               
                 CategoryName = categoryDto.CategoryName,
                 Description = categoryDto.Description
                  
            };

            dbcontext.Categories.Add(category);

            await dbcontext.SaveChangesAsync();

            return Ok(category.Id);

            
                        
        }

        [HttpPut]
        [Route("{id}")]

        public async Task<ActionResult> Update(int id,CreateCategoryDto categoryDto) 
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);



            var exisitingCategory = await dbcontext.Categories
                                .FindAsync(id);


           
            if (exisitingCategory is null) 
            {
                return NotFound("category not found");
            }
            
            exisitingCategory.CategoryName = categoryDto.CategoryName;
            exisitingCategory.Description = categoryDto.Description;
            await dbcontext.SaveChangesAsync();

            return NoContent();

        
        }


        [HttpDelete]
        [Route("{id}")]

        public async Task<ActionResult> Delete(int id) 
        {
            var existingCategory = await dbcontext.Categories
                                    .FindAsync(id);

            if(existingCategory is null) 
            {
                return NotFound(new {message=$"Category with id: {id} not found"});
            }

            dbcontext.Categories.Remove(existingCategory);
           await dbcontext.SaveChangesAsync();

            
            return Ok(existingCategory);
        
        }
    }
}
