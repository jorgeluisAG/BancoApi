using BancoApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetClientes() => Ok(await _clienteService.GetClientes());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCliente(int id)
    {
        var cliente = await _clienteService.GetCliente(id);
        if (cliente == null) return NotFound();
        return Ok(cliente);
    }

    [HttpPost]
    public async Task<IActionResult> CrearCliente([FromBody] Cliente cliente)
    {
        var nuevoCliente = await _clienteService.CrearCliente(cliente);
        return CreatedAtAction(nameof(GetCliente), new { id = nuevoCliente.IdCliente }, nuevoCliente);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarCliente(int id, [FromBody] Cliente cliente)
    {
        var actualizado = await _clienteService.ActualizarCliente(id, cliente);
        if (!actualizado) return BadRequest();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarCliente(int id)
    {
        var eliminado = await _clienteService.EliminarCliente(id);
        if (!eliminado) return NotFound();
        return NoContent();
    }

/*
    Esto es para en la consola de Nugets de traer las tablas en la base de datos
    🔹 SQL Server
    Scaffold-DbContext "Server=10.0.0.15;Database=BancoDB;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Force

    🔹 PostgreSQL
    Scaffold-DbContext "Host=localhost;Port=5432;Database=BancoDB;Username=postgres;Password=12345" Npgsql.EntityFrameworkCore.PostgreSQL -OutputDir Models -Force

    🔹 Oracle
    Scaffold-DbContext "User Id=PROD52;Password=prod52dev;Data Source=10.0.20.24:1521/PDBDEV;" Oracle.EntityFrameworkCore -OutputDir Models -Force

    🔹 DB2
    Scaffold-DbContext "Server=10.0.0.50:50000;Database=BCPDB;UID=db2user;PWD=db2pass;" IBM.EntityFrameworkCore -OutputDir Models -Force

    */

}
