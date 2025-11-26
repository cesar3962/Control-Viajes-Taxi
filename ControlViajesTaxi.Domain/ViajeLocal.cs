using System;
using System.Text.Json.Serialization; 

namespace ControlViajesTaxi.Domain
{
    public class ViajeLocal : Viaje
    {
        public string Distrito { get; set; } = string.Empty;

       
        [JsonConstructor]
        public ViajeLocal() { }
    }
}