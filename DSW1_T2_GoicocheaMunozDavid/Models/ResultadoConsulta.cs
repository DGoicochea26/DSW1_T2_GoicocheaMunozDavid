namespace DSW1_T2_GoicocheaMunozDavid.Models;

public class ResultadoConsulta<T>
{
    public bool Exito { get; private init; }
    public string Mensaje { get; private init; }
    public T Datos { get; private init; }

    public static ResultadoConsulta<T> Correcto(T datos)
    {
        return new ResultadoConsulta<T> { Exito = true, Datos = datos };
    }

    public static ResultadoConsulta<T> Fallido(string mensaje)
    {
        return new ResultadoConsulta<T> { Exito = false, Mensaje = mensaje };
    }
}
