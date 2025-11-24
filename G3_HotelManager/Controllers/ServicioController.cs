using G3_HotelManager.Data;
using G3_HotelManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G3_HotelManager.Controllers
{
    public class ServicioController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public ServicioController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var lista = await _appDbContext.Servicios.ToListAsync();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo(Servicio servicio)
        {
            await _appDbContext.Servicios.AddAsync(servicio);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Servicio servicio = await _appDbContext.Servicios.FirstAsync(s => s.Id == id);
            return View(servicio);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Servicio servicio)
        {
            _appDbContext.Servicios.Update(servicio);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Servicio servicio = await _appDbContext.Servicios.FirstAsync(s => s.Id == id);
            _appDbContext.Servicios.Remove(servicio);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
