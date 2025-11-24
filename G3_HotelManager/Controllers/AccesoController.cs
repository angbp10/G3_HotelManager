using G3_HotelManager.Data;
using G3_HotelManager.Models;
using G3_HotelManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace G3_HotelManager.Controllers
{
    public class AccesoController : Controller
    {
        private readonly AppDbContext _appDbContext;
        public AccesoController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [HttpGet]
        public IActionResult Registro()
        {
            
            ViewBag.Roles = _appDbContext.Roles.ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Registro(UsuarioVM usuarioVM)
        {
            ViewBag.Roles = _appDbContext.Roles.ToList();
            //Validacion para que los usuarios corrijan si hay errores de dormato o requerimiento 
            if (!ModelState.IsValid)
            {
                ViewData["Mensaje"] = "Por favor, corrija los errores de formato.";
                return View();
            }

            if (usuarioVM.Contraseña != usuarioVM.RepetirContraseña)
            {
                ViewData["Mensaje"] = "Las contraseñas no coinciden";
                return View();
            }

            
            var usuarioExistente = await _appDbContext.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == usuarioVM.Nombre);
            if (usuarioExistente != null)
            {
                ModelState.AddModelError("Nombre", "El nombre de usuario ya está en uso.");
                ViewData["Mensaje"] = "El nombre de usuario ya está en uso";
                return View();
            }

           
            var emailExistente = await _appDbContext.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == usuarioVM.Correo);
            if (emailExistente != null)
            {
                ModelState.AddModelError("Correo", "El correo electrónico ya está registrado.");
                ViewData["Mensaje"] = "El correo electrónico ya está registrado";
                return View();
            }

            Usuario usuario = new Usuario()
            {
                NombreUsuario = usuarioVM.Nombre,
                Correo = usuarioVM.Correo,
                Contraseña = usuarioVM.Contraseña,
                RolId = usuarioVM.RolId
            };
            await _appDbContext.Usuarios.AddAsync(usuario);
            await _appDbContext.SaveChangesAsync();
            if (usuario.Id != 0) return RedirectToAction("Login", "Acceso");
            ViewData["Mensaje"] = "El usuario no se pudo crear";
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            Usuario? usuario_encontrado = await _appDbContext.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Correo == loginVM.Correo && u.Contraseña == loginVM.Contraseña);

            if (usuario_encontrado == null)
            {
                ViewData["Mensaje"] = "Nombre de usuario o contraseña incorrectos";
                return View();
            }   

            switch (usuario_encontrado.Rol.Nombre)
            {
                case "Administrador":
                    return RedirectToAction("Index", "Administrador");
                case "Cliente":
                    return RedirectToAction("Index", "Cliente");
                case "PersonalMantenimiento":
                    return RedirectToAction("Index", "PersonalMantenimiento");
                case "Recepcion":
                    return RedirectToAction("Index", "Recepcion");
                case "Supervisor":
                    return RedirectToAction("Index", "Supervisor");
                default:
                    return RedirectToAction("Index", "Home");
            }
        }
    }
}
