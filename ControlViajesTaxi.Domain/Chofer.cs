using System;
using System.Collections.Generic;

namespace ControlViajesTaxi.Domain
{
    public class Chofer
    {
        public int Id { get; set; }

        
        public string Nombres { get; set; } = string.Empty;

        public string Dni { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public int Edad { get; set; }
        public string Licencia { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;

        // Relación: un chofer puede tener varios viajes
        public ICollection<Viaje>? Viajes { get; set; }

        public Chofer() { }

        public Chofer(int id, string nombres, string dni, DateTime fechaNacimiento, int edad, string licencia, string telefono)
        {
            Id = id;
            Nombres = nombres;
            Dni = dni;
            FechaNacimiento = fechaNacimiento;
            Edad = edad;
            Licencia = licencia;
            Telefono = telefono;
        }
    }
}