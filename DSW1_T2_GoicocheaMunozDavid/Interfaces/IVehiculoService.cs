using DSW1_T2_GoicocheaMunozDavid.Models;

namespace DSW1_T2_GoicocheaMunozDavid.Interfaces;

public interface IVehiculoService
{
    ResultadoConsulta<IEnumerable<Vehiculo>> Listar();
    ResultadoConsulta<Vehiculo> ObtenerPorId(int id);
    ResultadoConsulta<IEnumerable<Vehiculo>> Buscar(string marca, string modelo);
    ResultadoOperacion Registrar(Vehiculo vehiculo);
    ResultadoOperacion Actualizar(Vehiculo vehiculo);
    ResultadoOperacion Eliminar(int id);
    ResultadoOperacion Reservar(int id);
    ResultadoOperacion FinalizarReserva(int id);
}
