using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.Dtos.Products;
using WepApi.Model;

namespace WepApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ProductController(AppDbContext context,IMapper mapper)
        {
                _context = context;
            _mapper = mapper;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]ProductCreateDto request)
        {
            if(!ModelState.IsValid)  return NotFound();
            var existCategory = await _context.Categories.FindAsync(request.CategoryId);
            if (existCategory is null) return NotFound();
            await _context.Products.AddAsync(_mapper.Map<Product>(request));
           await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create),request);

        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response =await _context.Products.Where(p=>p.IsDeleted==false).Include(p => p.Category).AsNoTracking().ToListAsync();
            var mapper = _mapper.Map<List<ProductDto>>(response);
            return Ok(mapper);
        }

        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody]ProductUpdateDto request)
        {
            var existCategory = await _context.Categories.FindAsync(request.CategoryId);
            if (existCategory is null) return NotFound();
            var entity = await _context.Products.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (entity is null) return NotFound();
            _mapper.Map(request, entity);

            _context.Products.Update(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery]int id)
        {
            var proId = await _context.Products.FindAsync(id);
            if (proId is null) return BadRequest();
            proId.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
