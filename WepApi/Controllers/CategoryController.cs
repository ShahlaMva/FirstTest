using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.Dtos.Categories;
using WepApi.Model;

namespace WepApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public CategoryController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            var response = await _context.Categories.ToListAsync();
            var mapper = _mapper.Map<List<Category>>(response);
            return Ok(mapper);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var entity = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (entity == null) return NotFound();

            
            return Ok(_mapper.Map<CategoryDto>(entity));

        }

        [HttpDelete]
     
        public async Task<IActionResult> Delete([FromQuery]int? id) 
        {if (id == null) return NotFound();
            var entity = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (entity == null) return NotFound();
            _context.Categories.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CategoryCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            
            await _context.Categories.AddAsync(_mapper.Map<Category>(request));
           await _context.SaveChangesAsync();
           
         
            return CreatedAtAction("Create",request);
        }
        [HttpPut]
        public async Task<IActionResult> Update(int id,[FromBody]CategoryUpdateDto request)
        {
            
          
            var entity =await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c=>c.Id==id);
            if (entity == null) return NotFound();

            _mapper.Map(request, entity);
            _context.Categories.Update(entity);
            await _context.SaveChangesAsync();
            
            return Ok();
        }

    }
}
