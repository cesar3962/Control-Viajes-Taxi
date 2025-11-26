using ControlViajesTaxi.Domain;
using ControlViajesTaxi.Web.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);



// Servicios MVC y API
builder.Services.AddControllersWithViews();
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        
    });

// Configuración de Entity Framework Core para SQL Server
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyección de Dependencias (DI): ITarificador -> TarificadorService
builder.Services.AddScoped<ITarificador, TarificadorService>();

// Configuración de Swagger/OpenAPI (Documentación API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // dbContext.Database.Migrate(); // Usar si hay migraciones pendientes

    // Llama al método estático Seed para poblar Choferes y Viajes
    ControlViajesTaxi.Web.Data.Seeder.Seed(app);
}



// 3. PIPELINE HTTP (ORDEN DE EJECUCIÓN)


// Configuración para Entorno de Desarrollo (Swagger)
if (app.Environment.IsDevelopment())
{
    // HABILITAR SWAGGER UI SOLO EN DESARROLLO
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // Forzar la ruta del archivo JSON de la API
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Control Viajes Taxi API V1");
    });
}
else // Configuración de Producción
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Necesario para cargar CSS y archivos de Swagger
app.UseRouting();

// app.UseAuthorization(); // Si fuera necesario añadir seguridad

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();