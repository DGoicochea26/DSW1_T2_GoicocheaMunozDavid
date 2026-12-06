using DSW1_T2_GoicocheaMunozDavid.Interfaces;
using DSW1_T2_GoicocheaMunozDavid.Models;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_GoicocheaMunozDavid.Services;

public class VehiculoService : IVehiculoService
{
    private const string MensajeErrorBaseDatos =
        "No se pudo completar la operación por un problema con la base de datos. Verifique la conexión e intente nuevamente.";
    private const string MensajeIdInvalido = "El identificador del vehículo no es válido.";
    private const string MensajeNoEncontrado = "No se encontró un vehículo con el identificador indicado.";

    private readonly IVehiculoRepository _repositorio;

    public VehiculoService(IVehiculoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public ResultadoConsulta<IEnumerable<Vehiculo>> Listar()
    {
        return Consultar(() => _repositorio.Listar());
    }

    public ResultadoConsulta<Vehiculo> ObtenerPorId(int id)
    {
        if (id <= 0)
        {
            return ResultadoConsulta<Vehiculo>.Fallido(MensajeIdInvalido);
        }

        var resultado = Consultar(() => _repositorio.ObtenerPorId(id));
        if (resultado.Exito && resultado.Datos == null)
        {
            return ResultadoConsulta<Vehiculo>.Fallido(MensajeNoEncontrado);
        }

        return resultado;
    }

    public ResultadoConsulta<IEnumerable<Vehiculo>> Buscar(string marca, string modelo)
    {
        marca = LimpiarFiltro(marca);
        modelo = LimpiarFiltro(modelo);

        if (marca == null && modelo == null)
        {
            return ResultadoConsulta<IEnumerable<Vehiculo>>.Fallido("Ingrese la marca, el modelo o ambos para buscar.");
        }

        if ((marca != null && marca.Length > 60) || (modelo != null && modelo.Length > 60))
        {
            return ResultadoConsulta<IEnumerable<Vehiculo>>.Fallido("La marca y el modelo no pueden superar los 60 caracteres.");
        }

        return Consultar(() => _repositorio.Buscar(marca, modelo));
    }

    public ResultadoOperacion Registrar(Vehiculo vehiculo)
    {
        var errores = Validar(vehiculo, requiereId: false);
        if (errores.Count > 0)
        {
            return ResultadoOperacion.Invalido(errores);
        }

        var datos = Normalizar(vehiculo);
        return Ejecutar(() =>
        {
            var id = _repositorio.Registrar(datos);
            return ResultadoOperacion.Correcto($"Vehículo {datos.Placa} registrado correctamente (Id {id}).");
        });
    }

    public ResultadoOperacion Actualizar(Vehiculo vehiculo)
    {
        var errores = Validar(vehiculo, requiereId: true);
        if (errores.Count > 0)
        {
            return ResultadoOperacion.Invalido(errores);
        }

        var datos = Normalizar(vehiculo);
        return Ejecutar(() => _repositorio.Actualizar(datos) > 0
            ? ResultadoOperacion.Correcto($"Vehículo {datos.Placa} actualizado correctamente.")
            : ResultadoOperacion.Fallido(MensajeNoEncontrado));
    }

    public ResultadoOperacion Eliminar(int id)
    {
        if (id <= 0)
        {
            return ResultadoOperacion.Fallido(MensajeIdInvalido);
        }

        return Ejecutar(() => _repositorio.Eliminar(id) > 0
            ? ResultadoOperacion.Correcto("Vehículo eliminado correctamente.")
            : ResultadoOperacion.Fallido(MensajeNoEncontrado));
    }

    public ResultadoOperacion Reservar(int id)
    {
        var consulta = ObtenerPorId(id);
        if (!consulta.Exito)
        {
            return ResultadoOperacion.Fallido(consulta.Mensaje);
        }

        var vehiculo = consulta.Datos;
        if (vehiculo.Estado != EstadoVehiculo.Disponible)
        {
            return ResultadoOperacion.Fallido(
                $"No se puede reservar el vehículo {vehiculo.Placa}: su estado actual es {vehiculo.Estado}. Solo se pueden reservar vehículos Disponibles.");
        }

        return Ejecutar(() => _repositorio.Reservar(id) > 0
            ? ResultadoOperacion.Correcto($"El vehículo {vehiculo.Placa} ({vehiculo.Marca} {vehiculo.Modelo}) fue reservado correctamente.")
            : ResultadoOperacion.Fallido($"No se pudo reservar el vehículo {vehiculo.Placa} porque su estado cambió. Revise el listado e intente nuevamente."));
    }

    public ResultadoOperacion FinalizarReserva(int id)
    {
        var consulta = ObtenerPorId(id);
        if (!consulta.Exito)
        {
            return ResultadoOperacion.Fallido(consulta.Mensaje);
        }

        var vehiculo = consulta.Datos;
        if (vehiculo.Estado != EstadoVehiculo.Reservado)
        {
            return ResultadoOperacion.Fallido(
                $"No se puede finalizar la reserva del vehículo {vehiculo.Placa}: su estado actual es {vehiculo.Estado} y solo un vehículo Reservado tiene una reserva activa.");
        }

        return Ejecutar(() => _repositorio.FinalizarReserva(id) > 0
            ? ResultadoOperacion.Correcto($"Reserva finalizada. El vehículo {vehiculo.Placa} ({vehiculo.Marca} {vehiculo.Modelo}) volvió a estar Disponible.")
            : ResultadoOperacion.Fallido($"No se pudo finalizar la reserva del vehículo {vehiculo.Placa} porque su estado cambió. Revise el listado e intente nuevamente."));
    }

    private static List<string> Validar(Vehiculo vehiculo, bool requiereId)
    {
        var errores = new List<string>();

        if (vehiculo == null)
        {
            errores.Add("Los datos del vehículo son obligatorios.");
            return errores;
        }

        if (requiereId && vehiculo.Id <= 0)
        {
            errores.Add(MensajeIdInvalido);
        }

        ValidarTexto(errores, vehiculo.Placa, "La placa es obligatoria.", "La placa no puede superar los 10 caracteres.", 10);
        ValidarTexto(errores, vehiculo.Marca, "La marca es obligatoria.", "La marca no puede superar los 60 caracteres.", 60);
        ValidarTexto(errores, vehiculo.Modelo, "El modelo es obligatorio.", "El modelo no puede superar los 60 caracteres.", 60);

        if (vehiculo.Anio < Vehiculo.AnioMinimo || vehiculo.Anio > Vehiculo.AnioMaximo)
        {
            errores.Add($"El año es obligatorio y debe estar entre {Vehiculo.AnioMinimo} y {Vehiculo.AnioMaximo}.");
        }

        if (vehiculo.Precio <= 0)
        {
            errores.Add("El precio es obligatorio y debe ser mayor que cero.");
        }
        else if (vehiculo.Precio > Vehiculo.PrecioMaximo)
        {
            errores.Add($"El precio no puede superar {Vehiculo.PrecioMaximo:N2}.");
        }
        else if (decimal.Round(vehiculo.Precio, 2) != vehiculo.Precio)
        {
            errores.Add("El precio admite como máximo dos decimales.");
        }

        if (string.IsNullOrWhiteSpace(vehiculo.Estado))
        {
            errores.Add("El estado es obligatorio.");
        }
        else if (!EstadoVehiculo.Permitidos.Contains(vehiculo.Estado.Trim()))
        {
            errores.Add("El estado debe ser Disponible, Reservado o Mantenimiento.");
        }

        return errores;
    }

    private static void ValidarTexto(List<string> errores, string valor, string mensajeObligatorio, string mensajeLongitud, int longitudMaxima)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            errores.Add(mensajeObligatorio);
        }
        else if (valor.Trim().Length > longitudMaxima)
        {
            errores.Add(mensajeLongitud);
        }
    }

    private static Vehiculo Normalizar(Vehiculo vehiculo)
    {
        return new Vehiculo
        {
            Id = vehiculo.Id,
            Placa = vehiculo.Placa.Trim().ToUpperInvariant(),
            Marca = vehiculo.Marca.Trim(),
            Modelo = vehiculo.Modelo.Trim(),
            Anio = vehiculo.Anio,
            Precio = vehiculo.Precio,
            Estado = vehiculo.Estado.Trim()
        };
    }

    private static string LimpiarFiltro(string valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }

    private static ResultadoConsulta<T> Consultar<T>(Func<T> consulta)
    {
        try
        {
            return ResultadoConsulta<T>.Correcto(consulta());
        }
        catch (SqlException)
        {
            return ResultadoConsulta<T>.Fallido(MensajeErrorBaseDatos);
        }
    }

    private static ResultadoOperacion Ejecutar(Func<ResultadoOperacion> operacion)
    {
        try
        {
            return operacion();
        }
        catch (SqlException)
        {
            return ResultadoOperacion.Fallido(MensajeErrorBaseDatos);
        }
    }
}
