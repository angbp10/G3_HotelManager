using G3_HotelManager.Data;
using G3_HotelManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G3_HotelManager.Controllers
{
    public class HabitacionController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public HabitacionController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var lista = await _appDbContext.Habitaciones.ToListAsync();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo(Habitacion habitacion)
        {
            await _appDbContext.Habitaciones.AddAsync(habitacion);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Habitacion habitacion = await _appDbContext.Habitaciones.FirstAsync(h => h.Id == id);
            return View(habitacion);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Habitacion habitacion)
        {
            _appDbContext.Habitaciones.Update(habitacion);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Habitacion habitacion = await _appDbContext.Habitaciones.FirstAsync(h => h.Id == id);
            _appDbContext.Habitaciones.Remove(habitacion);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
