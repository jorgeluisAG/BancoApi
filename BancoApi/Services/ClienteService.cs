using BancoApi.Models;
using Microsoft.EntityFrameworkCore;

public class ClienteService : IClienteService
{
    private readonly BancoContext _context;

    public ClienteService(BancoContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> GetClientes() =>
        await _context.Clientes.Include(c => c.Movimientos).ToListAsync();

    public async Task<Cliente?> GetCliente(int id) =>
        await _context.Clientes.Include(c => c.Movimientos)
                               .FirstOrDefaultAsync(c => c.IdCliente == id);

    public async Task<Cliente> CrearCliente(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task<bool> ActualizarCliente(int id, Cliente cliente)
    {
        if (id != cliente.IdCliente) return false;
        _context.Entry(cliente).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarCliente(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null) return false;

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
        return true;
    }
}
