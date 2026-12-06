using System.Data;
using DSW1_T2_GoicocheaMunozDavid.Interfaces;
using DSW1_T2_GoicocheaMunozDavid.Models;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_GoicocheaMunozDavid.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly string _cadenaConexion;

    public VehiculoRepository(IConfiguration configuration)
    {
        _cadenaConexion = configuration.GetConnectionString("BDVEHICULOS2026")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'BDVEHICULOS2026' en appsettings.json.");
    }

    public IEnumerable<Vehiculo> Listar()
    {
        return LeerVehiculos("usp_ListarVehiculos");
    }

    public Vehiculo ObtenerPorId(int id)
    {
        return LeerVehiculos("usp_ObtenerVehiculo", comando =>
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id).FirstOrDefault();
    }

    public IEnumerable<Vehiculo> Buscar(string marca, string modelo)
    {
        return LeerVehiculos("usp_BuscarVehiculos", comando =>
        {
            comando.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = (object)marca ?? DBNull.Value;
            comando.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = (object)modelo ?? DBNull.Value;
        });
    }

    public int Registrar(Vehiculo vehiculo)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_RegistrarVehiculo");
        AgregarParametrosVehiculo(comando, vehiculo);
        conexion.Open();
        return Convert.ToInt32(comando.ExecuteScalar());
    }

    public int Actualizar(Vehiculo vehiculo)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, "usp_ActualizarVehiculo");
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = vehiculo.Id;
        AgregarParametrosVehiculo(comando, vehiculo);
        conexion.Open();
        return comando.ExecuteNonQuery();
    }

    public int Eliminar(int id)
    {
        return EjecutarPorId("usp_EliminarVehiculo", id);
    }

    public int Reservar(int id)
    {
        return EjecutarPorId("usp_ReservarVehiculo", id);
    }

    public int FinalizarReserva(int id)
    {
        return EjecutarPorId("usp_FinalizarReservaVehiculo", id);
    }

    private List<Vehiculo> LeerVehiculos(string procedimiento, Action<SqlCommand> configurarParametros = null)
    {
        var vehiculos = new List<Vehiculo>();

        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, procedimiento);
        configurarParametros?.Invoke(comando);
        conexion.Open();

        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            vehiculos.Add(MapearVehiculo(lector));
        }

        return vehiculos;
    }

    private int EjecutarPorId(string procedimiento, int id)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = CrearComando(conexion, procedimiento);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        conexion.Open();
        return comando.ExecuteNonQuery();
    }

    private static SqlCommand CrearComando(SqlConnection conexion, string procedimiento)
    {
        return new SqlCommand(procedimiento, conexion) { CommandType = CommandType.StoredProcedure };
    }

    private static void AgregarParametrosVehiculo(SqlCommand comando, Vehiculo vehiculo)
    {
        comando.Parameters.Add("@Placa", SqlDbType.VarChar, 10).Value = vehiculo.Placa;
        comando.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = vehiculo.Marca;
        comando.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = vehiculo.Modelo;
        comando.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;

        var precio = comando.Parameters.Add("@Precio", SqlDbType.Decimal);
        precio.Precision = 10;
        precio.Scale = 2;
        precio.Value = vehiculo.Precio;

        comando.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = vehiculo.Estado;
    }

    private static Vehiculo MapearVehiculo(SqlDataReader lector)
    {
        return new Vehiculo
        {
            Id = lector.GetInt32(lector.GetOrdinal("Id")),
            Placa = lector.GetString(lector.GetOrdinal("Placa")),
            Marca = lector.GetString(lector.GetOrdinal("Marca")),
            Modelo = lector.GetString(lector.GetOrdinal("Modelo")),
            Anio = lector.GetInt32(lector.GetOrdinal("Anio")),
            Precio = lector.GetDecimal(lector.GetOrdinal("Precio")),
            Estado = lector.GetString(lector.GetOrdinal("Estado"))
        };
    }
}
