using ParqueaderoCocorna.Domain.Entities;

namespace ParqueaderoCocorna.Strategy.Interfaces
{
    // Patrón Strategy - Interfaz para cálculo de tarifas
    public interface ITariffCalculation
    {
        /// <summary>
        /// Calcula el valor a pagar según minutos estacionado
        /// </summary>
        decimal Calculate(long minutesParked, Tariff tariff);

        /// <summary>
        /// Retorna descripción del cálculo
        /// </summary>
        string GetDescription();
    }
}