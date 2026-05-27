using System;
using ParqueaderoCocorna.Domain.Entities;
using ParqueaderoCocorna.Domain.Enums;
using ParqueaderoCocorna.Strategy.Interfaces;

namespace ParqueaderoCocorna.Strategy.Implementations
{
    // Cálculo de tarifa para motos
    public class MotorcycleTariffCalculation : ITariffCalculation
    {
        public decimal Calculate(long minutesParked, Tariff tariff)
        {
            if (minutesParked <= 0)
                throw new ArgumentException("Los minutos deben ser mayores a 0");
            if (tariff == null || tariff.BasePrice <= 0)
                throw new ArgumentException("Tarifa inválida");

            // Primeros 60 minutos = precio base
            if (minutesParked <= 60)
                return tariff.BasePrice;

            // Minutos adicionales: bloques de 30 minutos
            long additionalMinutes = minutesParked - 60;
            long blocks = (additionalMinutes + 29) / 30; // Redondea hacia arriba

            decimal additionalValue = tariff.AdditionalPrice * blocks;

            return tariff.BasePrice + additionalValue;
        }

        public string GetDescription()
        {
            return "Cálculo Moto: Precio base + adicionales por 30 min";
        }
    }

    // Cálculo de tarifa para carros
    public class CarTariffCalculation : ITariffCalculation
    {
        public decimal Calculate(long minutesParked, Tariff tariff)
        {
            if (minutesParked <= 0)
                throw new ArgumentException("Los minutos deben ser mayores a 0");
            if (tariff == null || tariff.BasePrice <= 0)
                throw new ArgumentException("Tarifa inválida");

            if (minutesParked <= 60)
                return tariff.BasePrice;

            long additionalMinutes = minutesParked - 60;
            long blocks = (additionalMinutes + 29) / 30;

            decimal additionalValue = tariff.AdditionalPrice * blocks;

            return tariff.BasePrice + additionalValue;
        }

        public string GetDescription()
        {
            return "Cálculo Carro: Precio base + adicionales por 30 min";
        }
    }

    // Cálculo de tarifa para buses
    public class BusTariffCalculation : ITariffCalculation
    {
        public decimal Calculate(long minutesParked, Tariff tariff)
        {
            if (minutesParked <= 0)
                throw new ArgumentException("Los minutos deben ser mayores a 0");
            if (tariff == null || tariff.BasePrice <= 0)
                throw new ArgumentException("Tarifa inválida");

            if (minutesParked <= 60)
                return tariff.BasePrice;

            long additionalMinutes = minutesParked - 60;
            long blocks = (additionalMinutes + 29) / 30;

            decimal additionalValue = tariff.AdditionalPrice * blocks;

            return tariff.BasePrice + additionalValue;
        }

        public string GetDescription()
        {
            return "Cálculo Bus: Precio base + adicionales por 30 min";
        }
    }

    // Factory para obtener la estrategia correcta
    public static class TariffCalculationFactory
    {
        public static ITariffCalculation GetCalculation(VehicleType vehicleType)
        {
            return vehicleType switch
            {
                VehicleType.Motorcycle => new MotorcycleTariffCalculation(),
                VehicleType.Car => new CarTariffCalculation(),
                VehicleType.Bus => new BusTariffCalculation(),
                _ => throw new ArgumentException($"Tipo de vehículo no soportado: {vehicleType}")
            };
        }
    }
}