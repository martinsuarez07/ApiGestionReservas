using LogicaAccesoADatos;
using LogicaAccesoADatos.Repositorios;
using LogicaAccesoDatos;
using LogicaAplicacion.CasosDeUso.CUHorarioDisponible;
using LogicaAplicacion.CasosDeUso.CULogin;
using LogicaAplicacion.CasosDeUso.CUReserva;
using LogicaAplicacion.CasosDeUso.CUUsuario;
using LogicaAplicacion.CasosDeUso.CUNegocio;
using LogicaAplicacion.ICasosDeUso.ICUNegocio;
using LogicaAplicacion.ICasosDeUso.HorarioDisponible;
using LogicaAplicacion.ICasosDeUso.ICUReserva;
using LogicaAplicacion.ICasosDeUso.ICUReserva.LogicaAplicacion.ICasosDeUso.ICUReserva;
using LogicaAplicacion.ICasosDeUso.ICUUsuario;
using LogicaNegocio.IRepositorio;
using LogicaAplicacion.CasosDeUso.CUServicio;
using LogicaAplicacion.ICasosDeUso.ICUServicio;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using ApiGestionReservas.Services;
using Microsoft.AspNetCore.Identity;
using LogicaNegocio.Entidades;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddScoped<IRepositorioReserva, RepositorioReserva>();
builder.Services.AddScoped<IRepositorioHorarioDisponible, RepositorioHorarioDisponible>();
builder.Services.AddScoped<IRepositorioServicio, RepositorioServicio>();
builder.Services.AddScoped<IRepositorioNegocio, RepositorioNegocio>();



builder.Services.AddScoped<ICUAltaServicio, CUAltaServicio>();
builder.Services.AddScoped<ICUListarServicios, CUListarServicios>();
builder.Services.AddScoped<ICUBuscarServicioPorId, CUBuscarServicioPorId>();
builder.Services.AddScoped<ICUModificarServicio, CUModificarServicio>();
builder.Services.AddScoped<ICUBajaServicio, CUBajaServicio>();
builder.Services.AddScoped<ICUListarServiciosPorNegocio, CUListarServiciosPorNegocio>();
builder.Services.AddScoped<ICURegistrarReserva, CURegistrarReserva>();
builder.Services.AddScoped<ICUAltaHorarioDisponible, CUAltaHorarioDisponible>();
builder .Services.AddScoped<ICUAltaUsuario, CUAltaUsuario>();
builder.Services.AddScoped<ICUListarHorariosPorDia, CUListarHorariosPorDia>();
builder.Services.AddScoped<ICUCancelarReserva, CUCancelarReserva>();
builder.Services.AddScoped<ICUConfirmarAsistencia, CUConfirmarAsistencia>();
builder.Services.AddScoped<ICUAltaNegocio, CUAltaNegocio>();
builder.Services.AddScoped<ICUListarNegocios, CUListarNegocios>();
builder.Services.AddScoped<ICUBuscarNegocioPorId, CUBuscarNegocioPorId>();
builder.Services.AddScoped<ICUModificarNegocio, CUModificarNegocio>();
builder.Services.AddScoped<ICUBajaNegocio, CUBajaNegocio>();
builder.Services.AddScoped<ICUMarcarNoAsistio, CUMarcarNoAsistio>();
builder.Services.AddScoped<ICUListarReservasUsuario, CUListarReservasUsuario>();
builder.Services.AddScoped<ICUListarReservasPorHorario, CUListarReservasPorHorario>();
builder.Services.AddScoped<ICUListarHorarios, CUListarHorarios>();
builder.Services.AddScoped<ICUVerRankingAsistencias, CUVerRankingAsistencias>();
builder.Services.AddScoped<ICUBuscarHorarioPorId, CUBuscarHorarioPorId>();
builder.Services.AddScoped<ICUModificarHorario, CUModificarHorario>();
builder.Services.AddScoped<ICUBajaHorario, CUBajaHorario>();
builder.Services.AddScoped<ICUBuscarUsuarioPorId, CUBuscarUsuarioPorId>();
builder.Services.AddScoped<ICUListarUsuarios, CUListarUsuarios>();
builder.Services.AddScoped<ICUModificarUsuario, CUModificarUsuario>();
builder.Services.AddScoped<ICUBajaUsuario, CUBajaUsuario>();
builder.Services.AddScoped<ICULogin, CULogin>();
builder.Services.AddScoped<JwtService>();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));



var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta configurar la clave JWT");

var key = Convert.FromBase64String(jwtKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(key),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}






app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
