using Xunit; 
using ControlViajesTaxi.Domain;
using System;

namespace ControlViajesTaxi.Tests
{
    
    public class TarificadorServiceTests
    {
        
        private readonly TarificadorService _tarificadorService = new TarificadorService();

        
        // PRUEBAS PARA VIAJE LOCAL
       

        [Fact]
        public void Local_SinTrafico_DebeCalcularTarifaBaseYDistancia()
        {
            // Preparar datos (10 Km sin recargos)
            var viaje = new ViajeLocal
            {
                Tipo = TipoViaje.Local,
                DistanciaKm = 10,
                ConTrafico = false
            };
            // Fórmula: 5.00 (Base) + (1.20 * 10km) = 17.00
            decimal esperado = 17.00m;

            
            decimal resultado = _tarificadorService.Calcular(viaje);

            // Verificar el resultado
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void Local_ConTrafico_DebeAplicarRecargo()
        {
            //  Preparar datos (5 Km con recargo de tráfico)
            var viaje = new ViajeLocal
            {
                Tipo = TipoViaje.Local,
                DistanciaKm = 5,
                ConTrafico = true // Recargo de $2.50
            };
            // Fórmula: 5.00 (Base) + (1.20 * 5km) + 2.50 (Trafico) = 13.50
            decimal esperado = 13.50m;

            // Ejecutar el cálculo
            decimal resultado = _tarificadorService.Calcular(viaje);

            //  Verificar el resultado
            Assert.Equal(esperado, resultado);
        }

        
        // PRUEBAS PARA VIAJE FUERA DE CIUDAD
        

        [Fact]
        public void FueraCiudad_ConLlamada_DebeIncluirTarifaBaseYRecargo()
        {
            // Preparar datos (20 Km con recargo por llamada)
            var viaje = new ViajeFueraCiudad
            {
                Tipo = TipoViaje.FueraCiudad,
                DistanciaKm = 20,
                PorLlamada = true // Recargo de $5.00
            };
            // Fórmula: 15.00 (Base) + (1.80 * 20km) + 5.00 (Llamada) = 56.00
            decimal esperado = 56.00m;

            // Ejecutar el cálculo
            decimal resultado = _tarificadorService.Calcular(viaje);

            //  Verificar el resultado
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void FueraCiudad_SinRecargos_DebeCalcularTarifaBaseYDistancia()
        {
            //  Preparar datos (50 Km, sin llamada)
            var viaje = new ViajeFueraCiudad
            {
                Tipo = TipoViaje.FueraCiudad,
                DistanciaKm = 50,
                PorLlamada = false
            };
            // Fórmula: 15.00 (Base) + (1.80 * 50km) = 105.00
            decimal esperado = 105.00m;

            //  Ejecutar el cálculo
            decimal resultado = _tarificadorService.Calcular(viaje);

            //  Verificar el resultado
            Assert.Equal(esperado, resultado);
        }
    }
}