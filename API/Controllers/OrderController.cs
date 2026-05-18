using API.Records;
using API.Records.Order;
using API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _service;

        public OrderController(OrderService service)
        {
            _service = service;
        }

        // GET api/order
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderRecord>>> GetAll()
        {
            var orders = await _service.GetAllAsync();
            return Ok(orders);
        }

        // GET api/order/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderRecord>> GetById(int id)
        {
            var order = await _service.GetByIdAsync(id);
            return order is null ? NotFound() : Ok(order);
        }

        // POST api/order
        [HttpPost]
        public async Task<ActionResult<OrderRecord>> Create(OrderRecord request)
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // DELETE api/order/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        // GET api/order/5
        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<OrderRecord>> GetByCustomerId(int customerId)
        {
            var order = await _service.GetByCustomerIdAsync(customerId);
            return Ok(order);
        }
    }
}
