
using DSW1_T2_REYNA_JULIO.Interfaces;
using DSW1_T2_REYNA_JULIO.Models;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_REYNA_JULIO.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly IVehiculoService _service;

        public VehiculoController(IVehiculoService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var vehiculos = await _service.ListarAsync();
            return View(vehiculos);
        }

        public IEnumerable<Vehiculo> ListarVehiculos()
        {
            return _service.ListarAsync().GetAwaiter().GetResult();
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
                return View(vehiculo);

            var resultado = await _service.RegistrarAsync(vehiculo);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(vehiculo);
            }

            TempData["Mensaje"] = resultado.Mensaje;

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var vehiculo = await _service.ObtenerPorIdAsync(id);

            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Vehiculo vehiculo)
        {
            if (id != vehiculo.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(vehiculo);

            var resultado = await _service.ActualizarAsync(vehiculo);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(vehiculo);
            }

            TempData["Mensaje"] = resultado.Mensaje;

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        [ActionName("Eliminar")]
        public async Task<IActionResult> MostrarEliminar(int id)
        {
            var vehiculo = await _service.ObtenerPorIdAsync(id);

            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _service.EliminarAsync(id);

            TempData["Mensaje"] = resultado.Mensaje;

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Buscar(string criterio)
        {
            criterio = criterio?.Trim() ?? string.Empty;

            var vehiculos = await _service.BuscarAsync(criterio);

            ViewBag.Criterio = criterio;

            return View(vehiculos);
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var vehiculo = await _service.ObtenerPorIdAsync(id);

            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        [HttpGet]
        public async Task<IActionResult> Reservar(int id)
        {
            var vehiculo = await _service.ObtenerPorIdAsync(id);

            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        [HttpPost]
        [ActionName("Reservar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReservarConfirmar(int id)
        {
            var resultado = await _service.ReservarAsync(id);

            TempData["Mensaje"] = resultado.Mensaje;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinalizarReserva(int id)
        {
            var resultado = await _service.FinalizarReservaAsync(id);

            TempData["Mensaje"] = resultado.Mensaje;

            return RedirectToAction(nameof(Index));
        }
    }
}