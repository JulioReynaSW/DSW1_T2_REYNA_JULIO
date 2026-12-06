
using DSW1_T2_REYNA_JULIO.Models;

namespace DSW1_T2_REYNA_JULIO.Interfaces
{
    public interface IVehiculoService
    {
        Task<List<Vehiculo>> ListarAsync();
        Task<Vehiculo?> ObtenerPorIdAsync(int id);
        Task<(bool Exito, string Mensaje)> RegistrarAsync(Vehiculo vehiculo);
        Task<(bool Exito, string Mensaje)> ActualizarAsync(Vehiculo vehiculo);
        Task<(bool Exito, string Mensaje)> EliminarAsync(int id);
        Task<(bool Exito, string Mensaje)> ReservarAsync(int id);
        Task<(bool Exito, string Mensaje)> FinalizarReservaAsync(int id);
        Task<List<Vehiculo>> BuscarAsync(string criterio);
    }
}
