using G3_HotelManager.Data;
using G3_HotelManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G3_HotelManager.Controllers
{
    public class PagoController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public PagoController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var lista = await _appDbContext.Pagos
                .Include(p => p.Factura)
                .ToListAsync();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Nuevo()
        {
            ViewBag.Facturas = _appDbContext.Facturas.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo(Pago pago)
        {
            await _appDbContext.Pagos.AddAsync(pago);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Pago pago = await _appDbContext.Pagos.FirstAsync(p => p.Id == id);
            ViewBag.Facturas = _appDbContext.Facturas.ToList();
            return View(pago);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Pago pago)
        {
            _appDbContext.Pagos.Update(pago);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Pago pago = await _appDbContext.Pagos.FirstAsync(p => p.Id == id);
            _appDbContext.Pagos.Remove(pago);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
