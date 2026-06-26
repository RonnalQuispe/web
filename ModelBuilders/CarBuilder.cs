using Best_Practices.Models;
using System;

namespace Best_Practices.ModelBuilders
{
    /// <summary>
    /// Patrón Builder para la construcción de objetos Car.
    /// 
    /// VENTAJAS:
    /// - Centraliza los valores por defecto en un único lugar (SRP).
    /// - Agregar una nueva propiedad en el próximo sprint = agregar un SetX() y su default.
    ///   El resto del código NO cambia (OCP - Open/Closed Principle).
    /// - Fluent API: permite encadenar métodos para mayor legibilidad.
    /// 
    /// USO:
    ///   var car = new CarBuilder().Build();                          // defaults
    ///   var car = new CarBuilder().SetModel("Explorer").Build();     // override parcial
    /// </summary>
    public class CarBuilder
    {
        // ── Defaults base ──────────────────────────────────────────
        private string _brand = "Ford";
        private string _model = "Mustang";
        private string _color = "Red";
        private int    _year  = DateTime.Now.Year; // NUEVO: año actual por defecto

        // ── Defaults sprint 2 (20 propiedades adicionales) ─────────
        private string _engineType              = "V8";
        private string _transmission            = "Automatic";
        private string _fuelType                = "Gasoline";
        private string _driveType               = "RWD";
        private int    _doors                   = 4;
        private int    _seats                   = 5;
        private double _engineDisplacement      = 5.0;
        private int    _horsePower              = 450;
        private int    _torque                  = 420;
        private string _bodyStyle               = "Coupe";
        private string _interiorColor           = "Black";
        private bool   _hasAirConditioning      = true;
        private bool   _hasSunroof              = false;
        private bool   _hasNavigationSystem     = true;
        private bool   _hasBluetooth            = true;
        private bool   _hasParkingSensors       = true;
        private bool   _hasBackupCamera         = true;
        private bool   _hasAdaptiveCruise       = false;
        private bool   _hasLaneAssist           = false;
        private string _warrantyYears           = "3 years / 36,000 miles";

        // ── Setters (fluent) ────────────────────────────────────────
        public CarBuilder SetBrand(string brand)              { _brand = brand;              return this; }
        public CarBuilder SetModel(string model)              { _model = model;              return this; }
        public CarBuilder SetColor(string color)              { _color = color;              return this; }
        public CarBuilder SetYear(int year)                   { _year = year;                return this; }
        public CarBuilder SetEngineType(string v)             { _engineType = v;             return this; }
        public CarBuilder SetTransmission(string v)           { _transmission = v;           return this; }
        public CarBuilder SetFuelType(string v)               { _fuelType = v;               return this; }
        public CarBuilder SetDriveType(string v)              { _driveType = v;              return this; }
        public CarBuilder SetDoors(int v)                     { _doors = v;                  return this; }
        public CarBuilder SetSeats(int v)                     { _seats = v;                  return this; }
        public CarBuilder SetEngineDisplacement(double v)     { _engineDisplacement = v;     return this; }
        public CarBuilder SetHorsePower(int v)                { _horsePower = v;             return this; }
        public CarBuilder SetTorque(int v)                    { _torque = v;                 return this; }
        public CarBuilder SetBodyStyle(string v)              { _bodyStyle = v;              return this; }
        public CarBuilder SetInteriorColor(string v)          { _interiorColor = v;          return this; }
        public CarBuilder SetHasAirConditioning(bool v)       { _hasAirConditioning = v;     return this; }
        public CarBuilder SetHasSunroof(bool v)               { _hasSunroof = v;             return this; }
        public CarBuilder SetHasNavigationSystem(bool v)      { _hasNavigationSystem = v;    return this; }
        public CarBuilder SetHasBluetooth(bool v)             { _hasBluetooth = v;           return this; }
        public CarBuilder SetHasParkingSensors(bool v)        { _hasParkingSensors = v;      return this; }
        public CarBuilder SetHasBackupCamera(bool v)          { _hasBackupCamera = v;        return this; }
        public CarBuilder SetHasAdaptiveCruise(bool v)        { _hasAdaptiveCruise = v;      return this; }
        public CarBuilder SetHasLaneAssist(bool v)            { _hasLaneAssist = v;          return this; }
        public CarBuilder SetWarrantyYears(string v)          { _warrantyYears = v;          return this; }

        /// <summary>
        /// Construye el objeto Car con todos los valores configurados.
        /// Aplica defaults automáticamente en propiedades no sobreescritas.
        /// </summary>
        public Car Build()
        {
            var car = new Car(_color, _brand, _model);

            // Propiedades básicas
            car.Year = _year;

            // Propiedades sprint 2
            car.EngineType              = _engineType;
            car.Transmission            = _transmission;
            car.FuelType                = _fuelType;
            car.DriveType               = _driveType;
            car.Doors                   = _doors;
            car.Seats                   = _seats;
            car.EngineDisplacement      = _engineDisplacement;
            car.HorsePower              = _horsePower;
            car.Torque                  = _torque;
            car.BodyStyle               = _bodyStyle;
            car.InteriorColor           = _interiorColor;
            car.HasAirConditioning      = _hasAirConditioning;
            car.HasSunroof              = _hasSunroof;
            car.HasNavigationSystem     = _hasNavigationSystem;
            car.HasBluetoothConnectivity = _hasBluetooth;
            car.HasParkingSensors       = _hasParkingSensors;
            car.HasBackupCamera         = _hasBackupCamera;
            car.HasAdaptiveCruiseControl = _hasAdaptiveCruise;
            car.HasLaneAssist           = _hasLaneAssist;
            car.WarrantyYears           = _warrantyYears;

            return car;
        }
    }
}
