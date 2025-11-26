using System;

namespace ControlViajesTaxi.Domain
{
    
    public class TarificadorService : ITarificador
    {
        public decimal Calcular(Viaje viaje)
        {
            

            if (viaje is ViajeLocal)
            {
                //calcular su tarifa
                return CalcularViajeLocal(viaje);
            }
            else if (viaje is ViajeFueraCiudad)
            {
                //calcular su tarifa
                return CalcularViajeFueraCiudad(viaje);
            }
            else
            {
                // Si el objeto no es reconocido como ViajeLocal o ViajeFueraCiudad
                throw new ArgumentException("Tipo de viaje no válido o no reconocido para la tarificación.");
            }
        }

        private decimal CalcularViajeLocal(Viaje viaje)
        {
            // Lógica de cálculo de tarifa local
            decimal tarifaBase = 5.00m;
            decimal costoPorKm = 1.20m;
            decimal recargoTrafico = viaje.ConTrafico ? 2.50m : 0m;

            decimal distanciaDecimal = (decimal)viaje.DistanciaKm;

            // Cálculo final
            decimal importe = tarifaBase + (costoPorKm * distanciaDecimal) + recargoTrafico;

            return Math.Round(importe, 2);
        }

        private decimal CalcularViajeFueraCiudad(Viaje viaje)
        {
            
            decimal tarifaBase = 15.00m;
            decimal costoPorKm = 1.80m;
            decimal recargoLlamada = viaje.PorLlamada ? 5.00m : 0m;

            
            decimal distanciaDecimal = (decimal)viaje.DistanciaKm;

            // Cálculo final
            decimal importe = tarifaBase + (costoPorKm * distanciaDecimal) + recargoLlamada;

            return Math.Round(importe, 2);
        }
    }
}