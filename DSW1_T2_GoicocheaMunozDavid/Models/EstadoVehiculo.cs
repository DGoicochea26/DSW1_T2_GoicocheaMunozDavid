namespace DSW1_T2_GoicocheaMunozDavid.Models;

public static class EstadoVehiculo
{
    public const string Disponible = "Disponible";
    public const string Reservado = "Reservado";
    public const string Mantenimiento = "Mantenimiento";

    public static readonly IReadOnlyList<string> Permitidos = new[] { Disponible, Reservado, Mantenimiento };
}
