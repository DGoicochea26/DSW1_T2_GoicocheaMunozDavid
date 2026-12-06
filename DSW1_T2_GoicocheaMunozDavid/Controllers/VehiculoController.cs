using DSW1_T2_GoicocheaMunozDavid.Interfaces;
using DSW1_T2_GoicocheaMunozDavid.Models;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_GoicocheaMunozDavid.Controllers;

public class VehiculoController : Controller
{
    private readonly IVehiculoService _vehiculoService;

    public VehiculoController(IVehiculoService vehiculoService)
    {
        _vehiculoService = vehiculoService;
    }

    [NonAction]
    public IEnumerable<Vehiculo> ListarVehiculos()
    {
        var resultado = _vehiculoService.Listar();
        if (!resultado.Exito)
        {
            TempData["Error"] = resultado.Mensaje;
            return Enumerable.Empty<Vehiculo>();
        }

        return resultado.Datos;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(ListarVehiculos());
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Vehiculo());
    }

    [HttpPost]
    public IActionResult Crear(Vehiculo vehiculo)
    {
        ModelState.Clear();

        var resultado = _vehiculoService.Registrar(vehiculo);
        if (resultado.Exito)
        {
            return VolverAlListado(resultado);
        }

        AgregarErrores(resultado);
        return View(vehiculo);
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var consulta = _vehiculoService.ObtenerPorId(id);
        if (!consulta.Exito)
        {
            TempData["Error"] = consulta.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        return View(consulta.Datos);
    }

    [HttpPost]
    public IActionResult Editar(Vehiculo vehiculo)
    {
        ModelState.Clear();

        var resultado = _vehiculoService.Actualizar(vehiculo);
        if (resultado.Exito)
        {
            return VolverAlListado(resultado);
        }

        AgregarErrores(resultado);
        return View(vehiculo);
    }

    [HttpPost]
    public IActionResult Eliminar(int id)
    {
        return VolverAlListado(_vehiculoService.Eliminar(id));
    }

    [HttpGet]
    public IActionResult Buscar(string marca, string modelo)
    {
        ViewData["Marca"] = marca;
        ViewData["Modelo"] = modelo;

        var seEnvioBusqueda = Request.Query.ContainsKey("marca") || Request.Query.ContainsKey("modelo");
        if (!seEnvioBusqueda)
        {
            return View();
        }

        var resultado = _vehiculoService.Buscar(marca, modelo);
        if (!resultado.Exito)
        {
            TempData["Error"] = resultado.Mensaje;
            return View();
        }

        return View(resultado.Datos);
    }

    [HttpGet]
    public IActionResult Detalle(int id)
    {
        var consulta = _vehiculoService.ObtenerPorId(id);
        if (!consulta.Exito)
        {
            TempData["Error"] = consulta.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        return View(consulta.Datos);
    }

    [HttpPost]
    public IActionResult Reservar(int id)
    {
        return VolverAlListado(_vehiculoService.Reservar(id));
    }

    [HttpPost]
    public IActionResult FinalizarReserva(int id)
    {
        return VolverAlListado(_vehiculoService.FinalizarReserva(id));
    }

    private IActionResult VolverAlListado(ResultadoOperacion resultado)
    {
        TempData[resultado.Exito ? "Exito" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    private void AgregarErrores(ResultadoOperacion resultado)
    {
        foreach (var error in resultado.Errores)
        {
            ModelState.AddModelError(string.Empty, error);
        }
    }
}
