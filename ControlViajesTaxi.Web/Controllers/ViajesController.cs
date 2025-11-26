using Microsoft.AspNetCore.Mvc;
using ControlViajesTaxi.Domain;
using ControlViajesTaxi.Web.Data;   
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ControlViajesTaxi.Web.Controllers
{
    
    public class ViajesController : Controller
    {
        private readonly ITarificador _tarificador;
        private readonly AppDbContext _context;

        public ViajesController(ITarificador tarificador, AppDbContext context)
        {
            _tarificador = tarificador;
            _context = context;
        }

        
        public IActionResult Index()
        {
            
            var viajes = _context.Viajes.Include(v => v.Chofer).ToList();
            return View(viajes);
        }

        // Acción GET 
        public IActionResult CreateLocal()
        {
            
            ViewBag.Choferes = new SelectList(_context.Choferes.ToList(), "Id", "Nombres");
            return View();
        }

        // Acción POST 
        [HttpPost]
        public async Task<IActionResult> CreateLocal(ViajeLocal viaje)
        {
            
            viaje.ImporteCalculado = _tarificador.Calcular(viaje);

            _context.Viajes.Add(viaje);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Acción GET 
        public IActionResult CreateFuera()
        {
            // Cargar la lista de Choferes para el Dropdown
            ViewBag.Choferes = new SelectList(_context.Choferes.ToList(), "Id", "Nombres");
            return View();
        }

        // Acción 
        [HttpPost]
        public async Task<IActionResult> CreateFuera(ViajeFueraCiudad viaje)
        {
          
            viaje.ImporteCalculado = _tarificador.Calcular(viaje);

            _context.Viajes.Add(viaje);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}