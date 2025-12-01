using BancoApi.Models;

public interface IMovimientoService
{
    Task<List<Movimiento>> GetMovimientos();
    Task<Movimiento?> GetMovimiento(int id);
    Task<Movimiento> CrearMovimiento(Movimiento movimiento);
    Task<bool> ActualizarMovimiento(int id, Movimiento movimiento);
    Task<bool> EliminarMovimiento(int id);
}
