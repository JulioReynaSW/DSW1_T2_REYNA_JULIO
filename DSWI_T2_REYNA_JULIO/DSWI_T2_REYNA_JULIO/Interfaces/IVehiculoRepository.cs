
using DSW1_T2_REYNA_JULIO.Models;

namespace DSW1_T2_REYNA_JULIO.Interfaces
{
    public interface IVehiculoRepository
    {
        Task<List<Vehiculo>> ListarAsync();
        Task<Vehiculo?> ObtenerPorIdAsync(int id);
        Task<int> RegistrarAsync(Vehiculo vehiculo);
        Task<bool> ActualizarAsync(Vehiculo vehiculo);
        Task<bool> EliminarAsync(int id);
        Task<bool> ReservarAsync(int id);
        Task<bool> FinalizarReservaAsync(int id);
        Task<List<Vehiculo>> BuscarAsync(string criterio);
    }
}
