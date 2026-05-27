using System;
using System.Text.RegularExpressions;
using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;

namespace ParqueaderoCocorna.Factory
{
    // Patrón Factory para crear vehículos
    public static class VehicleFactory
    {
        public static Vehicle Create(VehicleType type, string plate, string brand, string color)
        {
            Validate(plate, brand, color);

            return type switch
            {
                VehicleType.Motorcycle => CreateMotorcycle(plate, brand, color),
                VehicleType.Car => CreateCar(plate, brand, color),
                VehicleType.Bus => CreateBus(plate, brand, color),
                _ => throw new ArgumentException($"Tipo de vehículo no soportado: {type}")
            };
        }

        private static Vehicle CreateMotorcycle(string plate, string brand, string color)
        {
            return new Vehicle(plate, VehicleType.Motorcycle, brand, color);
        }

        private static Vehicle CreateCar(string plate, string brand, string color)
        {
            return new Vehicle(plate, VehicleType.Car, brand, color);
        }

        private static Vehicle CreateBus(string plate, string brand, string color)
        {
            return new Vehicle(plate, VehicleType.Bus, brand, color);
        }

        private static void Validate(string plate, string brand, string color)
        {
            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(plate))
                throw new ArgumentException("La placa no puede estar vacía");

            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("La marca no puede estar vacía");

            if (string.IsNullOrWhiteSpace(color))
                throw new ArgumentException("El color no puede estar vacío");

            // Validar formato de placa: ABC123 o ABC12A
            if (!Regex.IsMatch(plate, "^[A-Z]{3}[0-9]{3}$") && !Regex.IsMatch(plate, "^[A-Z]{3}[0-9]{2}[A-Z]$"))
                throw new ArgumentException("Formato de placa inválido. Usa: ABC123 o ABC12A");
        }
    }
}