using BancoApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// esto se usa cuando hay error de serializacion
//builder.Services.AddControllers()
//    .AddJsonOptions(x =>
//        x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
//    );

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar DbContext PostgreSQL
builder.Services.AddDbContext<BancoContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// PostgreSQL
// builder.Services.AddDbContext<BancoContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

// SQL Server
//builder.Services.AddDbContext<BancoContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection")));

// Oracle
//builder.Services.AddDbContext<BancoContext>(options =>
//    options.UseOracle(builder.Configuration.GetConnectionString("OracleConnection")));

// DB2
//builder.Services.AddDbContext<BancoContext>(options =>
//    options.UseDb2(builder.Configuration.GetConnectionString("DB2Connection")));





// Registrar servicios
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();


