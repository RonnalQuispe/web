using System;

namespace Best_Practices.Models
{
    /// <summary>
    /// Clase base abstracta para todos los vehículos.
    /// Se agregaron propiedades de negocio solicitadas:
    ///   - Year: año del vehículo (default: año actual)
    /// Preparada para recibir 20+ propiedades adicionales en el siguiente sprint
    /// sin romper constructores existentes gracias al patrón Builder.
    /// </summary>
    public abstract class Vehicle : IVehicle
    {
        #region Private properties
        private bool _isEngineOn { get; set; }
        #endregion

        #region Properties
        public readonly Guid ID;
        public virtual int Tires { get; set; }
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public double Gas { get; set; }
        public double FuelLimit { get; set; }

        // NUEVO: Año del vehículo (requerimiento de negocio sprint actual)
        public int Year { get; set; }

        // Propiedades preparadas para el siguiente sprint (sprint 2)
        // Se dejan como string vacío por defecto; el Builder las asignará
        public string EngineType { get; set; }
        public string Transmission { get; set; }
        public string FuelType { get; set; }
        public string DriveType { get; set; }
        public int Doors { get; set; }
        public int Seats { get; set; }
        public double EngineDisplacement { get; set; }
        public int HorsePower { get; set; }
        public int Torque { get; set; }
        public string BodyStyle { get; set; }
        public string InteriorColor { get; set; }
        public bool HasAirConditioning { get; set; }
        public bool HasSunroof { get; set; }
        public bool HasNavigationSystem { get; set; }
        public bool HasBluetoothConnectivity { get; set; }
        public bool HasParkingSensors { get; set; }
        public bool HasBackupCamera { get; set; }
        public bool HasAdaptiveCruiseControl { get; set; }
        public bool HasLaneAssist { get; set; }
        public string WarrantyYears { get; set; }
        #endregion

        #region Constructors
        public Vehicle(string color, string brand, string model, double fuelLimit = 10)
        {
            ID = Guid.NewGuid();
            Color = color;
            Brand = brand;
            Model = model;
            FuelLimit = fuelLimit;
            Year = DateTime.Now.Year; // NUEVO: año por defecto = año actual
        }
        #endregion

        #region Methods
        public void AddGas()
        {
            if (Gas <= FuelLimit)
            {
                Gas += 0.1;
            }
            else
            {
                throw new Exception("Gas Full");
            }
        }

        public void StartEngine()
        {
            if (_isEngineOn) throw new Exception("Engine is already on");
            if (NeedsGas()) throw new Exception("No enough gas. You need to go to Gas Station");
            _isEngineOn = true;
        }

        public bool NeedsGas() => !(Gas > 0);

        public bool IsEngineOn() => _isEngineOn;

        public void StopEngine()
        {
            if (!_isEngineOn) throw new Exception("Engine already stopped");
            _isEngineOn = false;
        }
        #endregion
    }
}
