using G3_HotelManager.Data;
using G3_HotelManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G3_HotelManager.Controllers
{
    public class FacturaController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public FacturaController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var lista = await _appDbContext.Facturas
                .Include(f => f.Reserva)
                .ToListAsync();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Nuevo()
        {
            ViewBag.Reservas = _appDbContext.Reservas.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo(Factura factura)
        {
            //Validacion para verificar la nueva factura
            ViewBag.Reservas = _appDbContext.Reservas.ToList();

            if (!ModelState.IsValid)
            {
                return View(factura);
            }
            // Validacion del total
            if (factura.Total <= 0)
            {
                ModelState.AddModelError("Total", "El Total no puede ser menor o igual que 0.");
                return View(factura);
            }
            // Validacion de la fecha de emision
            if (factura.FechaEmision.Date > DateTime.Today)
            {
                ModelState.AddModelError("FechaEmision", "La fecha de emisión no debe ser futura.");
                return View(factura);
            }
            await _appDbContext.Facturas.AddAsync(factura);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Factura factura = await _appDbContext.Facturas.FirstAsync(f => f.Id == id);
            ViewBag.Reservas = _appDbContext.Reservas.ToList();
            return View(factura);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Factura factura)
        {
            //Validación para editar las facturas
            ViewBag.Reservas = _appDbContext.Reservas.ToList(); 
            if (!ModelState.IsValid)
            {
                return View(factura);
            }
            // Validacion del total
            if (factura.Total <= 0)
            {
                ModelState.AddModelError("Total", "El Total no puede ser menor o igual que 0.");
                return View(factura);
            }
            // Validacion de la fecha de emision
            if (factura.FechaEmision.Date > DateTime.Today)
            {
                ModelState.AddModelError("FechaEmision", "La fecha de emisión no debe ser futura.");
                return View(factura);
            }
            _appDbContext.Facturas.Update(factura);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Factura factura = await _appDbContext.Facturas.FirstAsync(f => f.Id == id);
            _appDbContext.Facturas.Remove(factura);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
