using API.Records;
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly CustomerService _service;

    public CustomerController(CustomerService service)
    {
        _service = service;
    }

    // GET api/customer
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerRecord>>> GetAll()
    {
        var customers = await _service.GetAllAsync();
        return Ok(customers);
    }

    // GET api/customer/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerRecord>> GetById(int id)
    {
        var customer = await _service.GetByIdAsync(id);
        return customer is null ? NotFound() : Ok(customer);
    }

    // POST api/customer
    [HttpPost]
    public async Task<ActionResult<CustomerRecord>> Create(CustomerRecord request)
    {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/customer/5
    [HttpPut("{id}")]
    public async Task<ActionResult<CustomerRecord>> Update(int id, CustomerRecord request)
    {
        var updated = await _service.UpdateAsync(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE api/customer/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
