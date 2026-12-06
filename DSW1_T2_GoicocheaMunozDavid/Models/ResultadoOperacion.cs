namespace DSW1_T2_GoicocheaMunozDavid.Models;

public class ResultadoOperacion
{
    public bool Exito { get; private init; }
    public string Mensaje { get; private init; }
    public IReadOnlyList<string> Errores { get; private init; } = Array.Empty<string>();

    public static ResultadoOperacion Correcto(string mensaje)
    {
        return new ResultadoOperacion { Exito = true, Mensaje = mensaje };
    }

    public static ResultadoOperacion Fallido(string mensaje)
    {
        return new ResultadoOperacion { Exito = false, Mensaje = mensaje, Errores = new[] { mensaje } };
    }

    public static ResultadoOperacion Invalido(IEnumerable<string> errores)
    {
        return new ResultadoOperacion
        {
            Exito = false,
            Mensaje = "Revise los datos ingresados.",
            Errores = errores.ToList()
        };
    }
}
