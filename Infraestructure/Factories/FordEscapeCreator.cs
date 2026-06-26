using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    /// <summary>
    /// Factory Method concreto para crear un Ford Escape.
    /// Cumple OCP: se agrega un nuevo modelo creando una nueva clase,
    /// sin modificar los creators existentes (FordMustangCreator, FordExplorerCreator).
    /// Cumple SRP: esta clase tiene una única responsabilidad — crear el Ford Escape.
    /// </summary>
    public class FordEscapeCreator : Creator
    {
        public override Vehicle Create()
        {
            // Usa el Builder para configurar las propiedades específicas del Escape.
            // Las propiedades no sobreescritas toman sus valores por defecto del Builder.
            return new CarBuilder()
                .SetModel("Escape")
                .SetColor("Red")
                .SetBrand("Ford")
                .SetBodyStyle("SUV")
                .SetDriveType("AWD")
                .SetEngineType("V4")
                .SetEngineDisplacement(2.0)
                .SetHorsePower(250)
                .SetTorque(280)
                .SetHasSunroof(true)
                .Build();
        }
    }
}
