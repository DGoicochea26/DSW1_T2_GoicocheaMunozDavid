namespace DSW1_T2_GoicocheaMunozDavid.Models;

public class Vehiculo
{
    public const int AnioMinimo = 1950;
    public const decimal PrecioMaximo = 99999999.99m;

    public static int AnioMaximo => DateTime.Now.Year + 1;

    public int Id { get; set; }
    public string Placa { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Anio { get; set; }
    public decimal Precio { get; set; }
    public string Estado { get; set; }
}
