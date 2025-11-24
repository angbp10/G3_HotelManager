using G3_HotelManager.Data;
using G3_HotelManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G3_HotelManager.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _appDbContext;
        public UsuarioController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var lista = await _appDbContext.Usuarios.Include(u => u.Rol).ToListAsync();
            return View(lista);
        }
        [HttpGet]
        public IActionResult Nuevo()
        {
            ViewBag.Roles = _appDbContext.Roles.ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Nuevo(Usuario usuario)
        {
            await _appDbContext.Usuarios.AddAsync(usuario);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Usuario usuario = await _appDbContext.Usuarios.FirstAsync(u => u.Id == id);
            ViewBag.Roles = _appDbContext.Roles.ToList();
            return View(usuario);
        }
        [HttpPost]
        public async Task<IActionResult> Editar(Usuario usuario)
        {
            _appDbContext.Usuarios.Update(usuario);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Usuario usuario = await _appDbContext.Usuarios.FirstAsync(u => u.Id == id);
            _appDbContext.Usuarios.Remove(usuario);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
