using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ControlViajesTaxi.Domain
{
    public enum TipoViaje
    {
        Local,
        FueraCiudad
    }

    // Configuración para Deserialización Polimórfica
    [JsonPolymorphic]
    [JsonDerivedType(typeof(ViajeLocal), (int)TipoViaje.Local)]
    [JsonDerivedType(typeof(ViajeFueraCiudad), (int)TipoViaje.FueraCiudad)]
    public abstract class Viaje
    {
        public int Id { get; set; }
        public int ChoferId { get; set; }

        [JsonIgnore]
        public Chofer? Chofer { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;
        public double DistanciaKm { get; set; }
        public bool ConTrafico { get; set; }
        public bool PorLlamada { get; set; }

        [JsonConverter(typeof(TimeSpanConverter))]
        public TimeSpan HoraSalida { get; set; }

        public decimal ImporteCalculado { get; set; }
        

        
        
        public Viaje() { }
    }

    // Conversor necesario para manejar TimeSpan
    public class TimeSpanConverter : JsonConverter<TimeSpan>
    {
        public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return TimeSpan.Parse(reader.GetString() ?? "00:00:00");
        }

        public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}