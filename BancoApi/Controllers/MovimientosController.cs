using BancoApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MovimientosController : ControllerBase
{
    private readonly IMovimientoService _movimientoService;

    public MovimientosController(IMovimientoService movimientoService)
    {
        _movimientoService = movimientoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMovimientos() => Ok(await _movimientoService.GetMovimientos());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMovimiento(int id)
    {
        var mov = await _movimientoService.GetMovimiento(id);
        if (mov == null) return NotFound();
        return Ok(mov);
    }

    [HttpPost]
    public async Task<IActionResult> CrearMovimiento([FromBody] Movimiento movimiento)
    {
        var nuevoMov = await _movimientoService.CrearMovimiento(movimiento);
        return CreatedAtAction(nameof(GetMovimiento), new { id = nuevoMov.IdMovimiento }, nuevoMov);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarMovimiento(int id, [FromBody] Movimiento movimiento)
    {
        var actualizado = await _movimientoService.ActualizarMovimiento(id, movimiento);
        if (!actualizado) return BadRequest();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarMovimiento(int id)
    {
        var eliminado = await _movimientoService.EliminarMovimiento(id);
        if (!eliminado) return NotFound();
        return NoContent();
    }
}
