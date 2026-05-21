using cs5APBD.Models.DTOs;
using cs5APBD.Services;
using Microsoft.AspNetCore.Mvc;

namespace cs5APBD.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PCsController : ControllerBase
{
    private readonly IPCService _pcService;

    public PCsController(IPCService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PcResponseDto>>> GetAll()
    {
        var pcs = await _pcService.GetAllPcsAsync();
        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<ActionResult<PcWithComponentsDto>> GetComponents(int id)
    {
        var pc = await _pcService.GetPcWithComponentsAsync(id);
        if (pc == null) return NotFound();
        return Ok(pc);
    }

    [HttpPost]
    public async Task<ActionResult<PcResponseDto>> Create([FromBody] CreatePcRequestDto request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var created = await _pcService.CreatePcAsync(request);
        return CreatedAtAction(nameof(GetComponents), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PcResponseDto>> Update(int id, [FromBody] UpdatePcRequestDto request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var updated = await _pcService.UpdatePcAsync(id, request);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeletePcAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}