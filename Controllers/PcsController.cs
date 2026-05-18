using Microsoft.AspNetCore.Mvc;
using Task7.DTOs;
using Task7.Services;

namespace Task7.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PcsController : ControllerBase
    {
        private readonly IPcService _service;

        public PcsController(IPcService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pcs = _service.GetAllAsync();
            return Ok(pcs);
        }

        [HttpGet("{id:int}/components")]
        public async Task<IActionResult> GetById(int id)
        {
            var components = await _service.GetComponentsAsync(id);
            if (components == null)
                return NotFound();
            return Ok(components);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PcCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdPc = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdPc.Id }, createdPc);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] PcCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var update = await _service.UpdateAsync(id, dto);
            if (!update)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
