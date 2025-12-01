using BancoApi.Models;

public interface IClienteService
{
    Task<List<Cliente>> GetClientes();
    Task<Cliente?> GetCliente(int id);
    Task<Cliente> CrearCliente(Cliente cliente);
    Task<bool> ActualizarCliente(int id, Cliente cliente);
    Task<bool> EliminarCliente(int id);
}
