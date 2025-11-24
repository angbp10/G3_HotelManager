using G3_HotelManager.Data;
using G3_HotelManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G3_HotelManager.Controllers
{
    public class ReservaController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public ReservaController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var lista = await _appDbContext.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.Habitacion)
                .Include(r => r.Servicio)
                .ToListAsync();
            return View(lista);
        }
        // Validaciones para la disponibilidad de habitaciones
        private async Task<bool> EsHabitacionDisponible(int habitacionId, DateTime entrada, DateTime salida, int? reservaActualId = null)
        {
            var reservasConflictivas = await _appDbContext.Reservas
                .Where(r => r.HabitacionId == habitacionId &&
                            r.Id != (reservaActualId ?? 0) && 
                            entrada < r.FechaSalida &&
                            salida > r.FechaEntrada)
                .AnyAsync();

            return !reservasConflictivas; 
        }

        [HttpGet]
        public IActionResult Nuevo()
        {
            ViewBag.Usuarios = _appDbContext.Usuarios.ToList();
            ViewBag.Habitaciones = _appDbContext.Habitaciones.ToList();
            ViewBag.Servicios = _appDbContext.Servicios.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo(Reserva reserva)
        {
            // Validaciones para verificar la nueva factura
            ViewBag.Usuarios = _appDbContext.Usuarios.ToList();
            ViewBag.Habitaciones = _appDbContext.Habitaciones.ToList();
            ViewBag.Servicios = _appDbContext.Servicios.ToList();

            if (!ModelState.IsValid)
            {
                return View(reserva);
            }

            // Validacion para la fechas de las facturas
            if (reserva.FechaEntrada >= reserva.FechaSalida)
            {
                ModelState.AddModelError("FechaSalida", "La fecha de salida debe ser despues de la fecha de entrada.");
                return View(reserva);
            }
            if (reserva.FechaEntrada.Date < DateTime.Today.Date)
            {
                ModelState.AddModelError("FechaEntrada", "La reserva no puede ser en una fecha pasada.");
                return View(reserva);
            }

            // Validacion de las habitaciones disponibles
            if (!await EsHabitacionDisponible(reserva.HabitacionId, reserva.FechaEntrada, reserva.FechaSalida))
            {
                ModelState.AddModelError("HabitacionId", "La habitación seleccionada no está disponible en este rango de fechas.");
                return View(reserva);
            }

            await _appDbContext.Reservas.AddAsync(reserva);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Reserva reserva = await _appDbContext.Reservas.FirstAsync(r => r.Id == id);
            ViewBag.Usuarios = _appDbContext.Usuarios.ToList();
            ViewBag.Habitaciones = _appDbContext.Habitaciones.ToList();
            ViewBag.Servicios = _appDbContext.Servicios.ToList();
            return View(reserva);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Reserva reserva)        
        {
            // Validacion para la nueva reserva
            ViewBag.Usuarios = _appDbContext.Usuarios.ToList();
            ViewBag.Habitaciones = _appDbContext.Habitaciones.ToList();
            ViewBag.Servicios = _appDbContext.Servicios.ToList();

            if (!ModelState.IsValid)
            {
                return View(reserva);
            }

            // Validacion para editar las fechas
            if (reserva.FechaEntrada >= reserva.FechaSalida)
            {
                ModelState.AddModelError("FechaSalida", "La fecha de salida debe ser despues de la fecha de entrada.");
                return View(reserva);
            }
            if (reserva.FechaEntrada.Date < DateTime.Today.Date)
            {
                ModelState.AddModelError("FechaEntrada", "La reserva no puede ser en una fecha pasada.");
                return View(reserva);
            }

            // Validacion para editar la disponibilidad
            if (!await EsHabitacionDisponible(reserva.HabitacionId, reserva.FechaEntrada, reserva.FechaSalida, reserva.Id))
            {
                ModelState.AddModelError("HabitacionId", "La habitación seleccionada no está disponible en este rango de fechas.");
                return View(reserva);
            }
            _appDbContext.Reservas.Update(reserva);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Reserva reserva = await _appDbContext.Reservas.FirstAsync(r => r.Id == id);
            _appDbContext.Reservas.Remove(reserva);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
