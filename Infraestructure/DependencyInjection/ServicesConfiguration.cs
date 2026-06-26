using Best_Practices.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Best_Practices.Infraestructure.DependencyInjection
{
    /// <summary>
    /// Clase de configuración de servicios para inyección de dependencias.
    /// Centraliza el registro de servicios y permite intercambiar implementaciones
    /// sin modificar el resto del código (Principio DIP de SOLID).
    /// </summary>
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // CORRECCIÓN BUG: Se cambia AddTransient por AddSingleton.
            // MyVehiclesRepository usa almacenamiento en memoria, por lo que debe existir
            // una sola instancia durante toda la vida de la aplicación.
            // SWAP DB: Cuando la BD esté lista, cambiar esta línea a:
            //   services.AddScoped<IVehicleRepository, DBVehicleRepository>();
            services.AddSingleton<IVehicleRepository, MyVehiclesRepository>();
        }
    }
}
