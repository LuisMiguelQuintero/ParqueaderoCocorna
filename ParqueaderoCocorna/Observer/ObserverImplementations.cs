using System;
using ParqueaderoCocorna.Domain.Entities;

namespace ParqueaderoCocorna.Observer
{
    // Observer para notificaciones de pago
    public class PaymentNotificationObserver : IObserver
    {
        public void Update(Registry registry)
        {
            string message = $"Pago confirmado - Placa: {registry.Vehicle.Plate} | " +
                           $"Monto: ${registry.AmountPaid} | Tiempo: {registry.MinutesParked} min";

            SendNotification(message);
        }

        private void SendNotification(string message)
        {
            System.Diagnostics.Debug.WriteLine($"[Notificación Pago] {message}");
        }
    }

    // Observer para generar reportes
    public class ReportObserver : IObserver
    {
        public void Update(Registry registry)
        {
            string message = $"Registro finalizado - Placa: {registry.Vehicle.Plate} | " +
                           $"Tipo: {registry.Vehicle.Type} | Pago: ${registry.AmountPaid}";

            LogReport(message);
        }

        private void LogReport(string message)
        {
            System.Diagnostics.Debug.WriteLine($"[Reporte] {message}");
        }
    }

    // Observer para alertas de seguridad
    public class SecurityAlertObserver : IObserver
    {
        public void Update(Registry registry)
        {
            // Alertar si el tiempo excede 12 horas
            if (registry.MinutesParked > 720) // 12 horas en minutos
            {
                string alert = $"Alerta de seguridad: Vehículo {registry.Vehicle.Plate} " +
                             $"estacionado por más de 12 horas";

                LogAlert(alert);
            }
        }

        private void LogAlert(string message)
        {
            System.Diagnostics.Debug.WriteLine($"[Alerta Seguridad] {message}");
        }
    }
}