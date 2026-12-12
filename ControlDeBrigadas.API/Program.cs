using ControlDeBrigadas.API.Database;
using ControlDeBrigadas.API.Services.Brigadas;
using ControlDeBrigadas.API.Services.Members;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();

//TODO : conexión a la base de datos, se debe agregar el paquete Microsoft.EntityFrameworkCore.Sqlite
builder.Services.AddDbContext<BrigadasDbContext>(options =>

    options.UseSqlite(builder.Configuration.GetConnectionString("BrigadasDbConnection"))
);


//*Permite que se pueda inyectar BrigadasService e IMembersService en los controladores osea:
//*no es necesario instanciarlo en cada controlador, sino que se puede inyectar directamente en el constructor del controlador.
builder.Services.AddTransient<IBrigadaService, BrigadasService>();
builder.Services.AddTransient<IMembersService, MembersService>(); 

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
