
using System.Data;
using DSW1_T2_REYNA_JULIO.Data;
using DSW1_T2_REYNA_JULIO.Interfaces;
using DSW1_T2_REYNA_JULIO.Models;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_REYNA_JULIO.Repositories
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly ConexionBD _conexion;

        public VehiculoRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<Vehiculo>> ListarAsync()
        {
            var lista = new List<Vehiculo>();

            using var cn = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("usp_ListarVehiculos", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            await cn.OpenAsync();

            using var dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                lista.Add(MapearVehiculo(dr));
            }

            return lista;
        }

        public async Task<Vehiculo?> ObtenerPorIdAsync(int id)
        {
            const string sql = @"
                SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
                FROM Vehiculos
                WHERE Id = @Id";

            using var cn = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await cn.OpenAsync();

            using var dr = await cmd.ExecuteReaderAsync();

            return await dr.ReadAsync() ? MapearVehiculo(dr) : null;
        }

        public async Task<int> RegistrarAsync(Vehiculo vehiculo)
        {
            using var cn = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("usp_RegistrarVehiculo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            AgregarParametrosVehiculo(cmd, vehiculo);

            await cn.OpenAsync();

            var resultado = await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(resultado);
        }

        public async Task<bool> ActualizarAsync(Vehiculo vehiculo)
        {
            using var cn = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("usp_ActualizarVehiculo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = vehiculo.Id;

            AgregarParametrosVehiculo(cmd, vehiculo);

            await cn.OpenAsync();

            var resultado = await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            using var cn = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("usp_EliminarVehiculo", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await cn.OpenAsync();

            var resultado = await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<bool> ReservarAsync(int id)
        {
            return await EjecutarCambioEstadoAsync(
                "usp_ReservarVehiculo", id);
        }

        public async Task<bool> FinalizarReservaAsync(int id)
        {
            return await EjecutarCambioEstadoAsync(
                "usp_FinalizarReserva", id);
        }

        public async Task<List<Vehiculo>> BuscarAsync(string criterio)
        {
            var lista = new List<Vehiculo>();

            using var cn = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand("usp_BuscarVehiculos", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Criterio", SqlDbType.VarChar, 100)
                .Value = criterio;

            await cn.OpenAsync();

            using var dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                lista.Add(MapearVehiculo(dr));
            }

            return lista;
        }

        private async Task<bool> EjecutarCambioEstadoAsync(
            string procedimiento, int id)
        {
            using var cn = _conexion.ObtenerConexion();
            using var cmd = new SqlCommand(procedimiento, cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await cn.OpenAsync();

            var resultado = await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(resultado) > 0;
        }

        private static void AgregarParametrosVehiculo(
            SqlCommand cmd, Vehiculo vehiculo)
        {
            cmd.Parameters.Add("@Placa", SqlDbType.VarChar, 10)
                .Value = vehiculo.Placa;

            cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 60)
                .Value = vehiculo.Marca;

            cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 60)
                .Value = vehiculo.Modelo;

            cmd.Parameters.Add("@Anio", SqlDbType.Int)
                .Value = vehiculo.Anio;

            var precio = cmd.Parameters.Add("@Precio", SqlDbType.Decimal);
            precio.Precision = 10;
            precio.Scale = 2;
            precio.Value = vehiculo.Precio;

            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20)
                .Value = vehiculo.Estado;
        }

        private static Vehiculo MapearVehiculo(SqlDataReader dr)
        {
            return new Vehiculo
            {
                Id = Convert.ToInt32(dr["Id"]),
                Placa = dr["Placa"].ToString()!,
                Marca = dr["Marca"].ToString()!,
                Modelo = dr["Modelo"].ToString()!,
                Anio = Convert.ToInt32(dr["Anio"]),
                Precio = Convert.ToDecimal(dr["Precio"]),
                Estado = dr["Estado"].ToString()!
            };
        }
    }
}
