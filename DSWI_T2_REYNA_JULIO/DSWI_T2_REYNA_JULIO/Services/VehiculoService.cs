
using DSW1_T2_REYNA_JULIO.Interfaces;
using DSW1_T2_REYNA_JULIO.Models;

namespace DSW1_T2_REYNA_JULIO.Services
{
    public class VehiculoService : IVehiculoService
    {
        private readonly IVehiculoRepository _repository;

        public VehiculoService(IVehiculoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Vehiculo>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Vehiculo?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task<(bool Exito, string Mensaje)> RegistrarAsync(
            Vehiculo vehiculo)
        {
            string error = ValidarVehiculo(vehiculo);

            if (error != string.Empty)
                return (false, error);

            vehiculo.Estado = "Disponible";

            int id = await _repository.RegistrarAsync(vehiculo);

            return id > 0
                ? (true, "Vehículo registrado correctamente.")
                : (false, "No se pudo registrar el vehículo.");
        }

        public async Task<(bool Exito, string Mensaje)> ActualizarAsync(
            Vehiculo vehiculo)
        {
            if (vehiculo.Id <= 0)
                return (false, "Identificador de vehículo inválido.");

            string error = ValidarVehiculo(vehiculo);

            if (error != string.Empty)
                return (false, error);

            var existente = await _repository.ObtenerPorIdAsync(vehiculo.Id);

            if (existente == null)
                return (false, "El vehículo no existe.");

            bool actualizado = await _repository.ActualizarAsync(vehiculo);

            return actualizado
                ? (true, "Vehículo actualizado correctamente.")
                : (false, "No se pudo actualizar el vehículo.");
        }

        public async Task<(bool Exito, string Mensaje)> EliminarAsync(int id)
        {
            if (id <= 0)
                return (false, "Identificador de vehículo inválido.");

            var existente = await _repository.ObtenerPorIdAsync(id);

            if (existente == null)
                return (false, "El vehículo no existe.");

            if (existente.Estado == "Reservado")
                return (false, "No se puede eliminar un vehículo reservado.");

            bool eliminado = await _repository.EliminarAsync(id);

            return eliminado
                ? (true, "Vehículo eliminado correctamente.")
                : (false, "No se pudo eliminar el vehículo.");
        }

        public async Task<(bool Exito, string Mensaje)> ReservarAsync(int id)
        {
            if (id <= 0)
                return (false, "Identificador de vehículo inválido.");

            var vehiculo = await _repository.ObtenerPorIdAsync(id);

            if (vehiculo == null)
                return (false, "El vehículo no existe.");

            if (vehiculo.Estado != "Disponible")
                return (false, "El vehículo no está disponible para reservar.");

            bool reservado = await _repository.ReservarAsync(id);

            return reservado
                ? (true, "Reserva realizada correctamente.")
                : (false, "No se pudo reservar el vehículo.");
        }

        public async Task<(bool Exito, string Mensaje)> FinalizarReservaAsync(
            int id)
        {
            if (id <= 0)
                return (false, "Identificador de vehículo inválido.");

            var vehiculo = await _repository.ObtenerPorIdAsync(id);

            if (vehiculo == null)
                return (false, "El vehículo no existe.");

            if (vehiculo.Estado != "Reservado")
                return (false, "El vehículo no tiene una reserva activa.");

            bool finalizado = await _repository.FinalizarReservaAsync(id);

            return finalizado
                ? (true, "Reserva finalizada correctamente.")
                : (false, "No se pudo finalizar la reserva.");
        }

        public async Task<List<Vehiculo>> BuscarAsync(string criterio)
        {
            criterio = criterio?.Trim() ?? string.Empty;

            if (criterio.Length > 100)
                return new List<Vehiculo>();

            return await _repository.BuscarAsync(criterio);
        }

        private static string ValidarVehiculo(Vehiculo vehiculo)
        {
            if (vehiculo == null)
                return "Los datos del vehículo son obligatorios.";

            if (string.IsNullOrWhiteSpace(vehiculo.Placa))
                return "La placa es obligatoria.";

            if (vehiculo.Placa.Length > 10)
                return "La placa no puede superar 10 caracteres.";

            if (string.IsNullOrWhiteSpace(vehiculo.Marca))
                return "La marca es obligatoria.";

            if (vehiculo.Marca.Length > 60)
                return "La marca no puede superar 60 caracteres.";

            if (string.IsNullOrWhiteSpace(vehiculo.Modelo))
                return "El modelo es obligatorio.";

            if (vehiculo.Modelo.Length > 60)
                return "El modelo no puede superar 60 caracteres.";

            if (vehiculo.Anio < 1900 || vehiculo.Anio > 2100)
                return "El año del vehículo no es válido.";

            if (vehiculo.Precio <= 0)
                return "El precio debe ser mayor que cero.";

            string[] estados =
            {
                "Disponible",
                "Reservado",
                "Mantenimiento"
            };

            if (!estados.Contains(vehiculo.Estado))
                return "El estado del vehículo no es válido.";

            return string.Empty;
        }
    }
}
