using System;
using System.Text.Json.Serialization; 

namespace ControlViajesTaxi.Domain
{
    public class ViajeFueraCiudad : Viaje
    {
        public string CiudadDestino { get; set; } = string.Empty;

        
        [JsonConstructor]
        public ViajeFueraCiudad() { }
    }
}