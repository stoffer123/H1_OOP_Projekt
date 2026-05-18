using API.Records;
using API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }

        // GET api/product
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductRecord>>> GetAll()
        {
            var products = await _service.GetAllAsync();
            return Ok(products);
        }

        // GET api/product/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductRecord>> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);
            return product is null ? NotFound() : Ok(product);
        }

        // POST api/product
        [HttpPost]
        public async Task<ActionResult<ProductRecord>> Create(ProductRecord request)
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT api/product/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductRecord>> Update(int id, ProductRecord request)
        {
            var updated = await _service.UpdateAsync(id, request);
            return updated is null ? NotFound() : Ok(updated);
        }

        // DELETE api/product/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
