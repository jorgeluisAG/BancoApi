using BancoApi.Models;
using Microsoft.EntityFrameworkCore;

public class MovimientoService : IMovimientoService
{
    private readonly BancoContext _context;

    public MovimientoService(BancoContext context)
    {
        _context = context;
    }

    public async Task<List<Movimiento>> GetMovimientos() =>
        await _context.Movimientos.Include(m => m.IdClienteNavigation).ToListAsync();

    public async Task<Movimiento?> GetMovimiento(int id) =>
        await _context.Movimientos.Include(m => m.IdClienteNavigation)
                                   .FirstOrDefaultAsync(m => m.IdMovimiento == id);

    public async Task<Movimiento> CrearMovimiento(Movimiento movimiento)
    {
        _context.Movimientos.Add(movimiento);
        await _context.SaveChangesAsync();
        return movimiento;
    }

    public async Task<bool> ActualizarMovimiento(int id, Movimiento movimiento)
    {
        if (id != movimiento.IdMovimiento) return false;
        _context.Entry(movimiento).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarMovimiento(int id)
    {
        var movimiento = await _context.Movimientos.FindAsync(id);
        if (movimiento == null) return false;

        _context.Movimientos.Remove(movimiento);
        await _context.SaveChangesAsync();
        return true;
    }
}
