using ControlViajesTaxi.Domain;

namespace ControlViajesTaxi.Web.Data;

public static class Seeder
{
    public static void Seed(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();

        if (!db.Choferes.Any())
        {
            var c1 = new Chofer { Dni = "12345678", Nombres = "Juan Perez", FechaNacimiento = DateTime.UtcNow.AddYears(-35) };
            var c2 = new Chofer { Dni = "87654321", Nombres = "Maria Diaz", FechaNacimiento = DateTime.UtcNow.AddYears(-29) };
            db.Choferes.AddRange(c1, c2);
            db.SaveChanges();

            db.Viajes.Add(new ViajeLocal
            {
                ChoferId = c1.Id, Fecha = DateTime.UtcNow.Date, DistanciaKm = 8.2, ConTrafico = true, PorLlamada = true,
                HoraSalida = new TimeSpan(8, 30, 0), Distrito = "Miraflores", ImporteCalculado = 0
            });
            db.Viajes.Add(new ViajeFueraCiudad
            {
                ChoferId = c2.Id, Fecha = DateTime.UtcNow.Date, DistanciaKm = 120, ConTrafico = false, PorLlamada = false,
                HoraSalida = new TimeSpan(14, 10, 0), CiudadDestino = "Cañete", ImporteCalculado = 0
            });
            db.SaveChanges();
        }
    }
}