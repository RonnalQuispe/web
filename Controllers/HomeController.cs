using Best_Practices.Infraestructure.Factories;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;

namespace Best_Practices.Controllers
{
    /// <summary>
    /// Controlador principal de la aplicación.
    /// 
    /// PRINCIPIO DIP aplicado: el controlador depende ÚNICAMENTE de la interfaz
    /// IVehicleRepository, no de ninguna implementación concreta.
    /// Esto permite intercambiar MyVehiclesRepository ↔ DBVehicleRepository
    /// con un solo cambio en ServicesConfiguration.cs.
    /// 
    /// CORRECCIÓN BUG: Index() ahora usa _vehicleRepository.GetVehicles()
    /// en lugar de acceder directamente al Singleton VehicleCollection.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IVehicleRepository _vehicleRepository;

        public HomeController(IVehicleRepository vehicleRepository, ILogger<HomeController> logger)
        {
            _vehicleRepository = vehicleRepository;
            _logger = logger;
        }

        /// <summary>
        /// CORRECCIÓN BUG: Se usa _vehicleRepository.GetVehicles() para mantener
        /// consistencia arquitectural. Ya no se accede al Singleton directamente.
        /// </summary>
        public IActionResult Index()
        {
            var model = new HomeViewModel();
            // ANTES (bug): model.Vehicles = VehicleCollection.Instance.Vehicles;
            // AHORA (correcto - DIP aplicado):
            model.Vehicles = _vehicleRepository.GetVehicles();

            string error = Request.Query.ContainsKey("error")
                ? Request.Query["error"].ToString()
                : null;
            ViewBag.ErrorMessage = error;

            return View(model);
        }

        /// <summary>
        /// Agrega un Ford Mustang usando el Factory Method correspondiente.
        /// El Builder aplica los defaults automáticamente (año actual incluido).
        /// </summary>
        [HttpGet]
        public IActionResult AddMustang()
        {
            var factory = new FordMustangCreator();
            var vehicle = factory.Create();
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        /// <summary>
        /// Agrega un Ford Explorer usando el Factory Method correspondiente.
        /// </summary>
        [HttpGet]
        public IActionResult AddExplorer()
        {
            var factory = new FordExplorerCreator();
            var vehicle = factory.Create();
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        /// <summary>
        /// NUEVO: Agrega un Ford Escape usando el nuevo Factory Method.
        /// Implementa OCP: nuevo modelo = nueva clase Creator, sin modificar existentes.
        /// </summary>
        [HttpGet]
        public IActionResult AddEscape()
        {
            var factory = new FordEscapeCreator();
            var vehicle = factory.Create();
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        [HttpGet]
        public IActionResult StartEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StartEngine();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult AddGas(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.AddGas();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StopEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StopEngine();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
