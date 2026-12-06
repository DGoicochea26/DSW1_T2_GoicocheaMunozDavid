using DSW1_T2_GoicocheaMunozDavid.Models;

namespace DSW1_T2_GoicocheaMunozDavid.Interfaces;

public interface IVehiculoRepository
{
    IEnumerable<Vehiculo> Listar();
    Vehiculo ObtenerPorId(int id);
    IEnumerable<Vehiculo> Buscar(string marca, string modelo);
    int Registrar(Vehiculo vehiculo);
    int Actualizar(Vehiculo vehiculo);
    int Eliminar(int id);
    int Reservar(int id);
    int FinalizarReserva(int id);
}
