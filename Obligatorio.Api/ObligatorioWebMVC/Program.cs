//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllersWithViews();
//builder.Services.AddSession();
//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthorization();
//app.UseSession();
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.Run();

using Humanizer.Configuration;
using LogicaAccesoDatos;
using LogicaAccesoDatos.Repositorios;
using LogicaAplicacion.CasosDeUso.CUAtleta;
using LogicaAplicacion.CasosDeUso.CUDisciplina;
using LogicaAplicacion.CasosDeUso.CUEvento;
using LogicaAplicacion.CasosDeUso.CUPuntajeAtleta;
using LogicaAplicacion.CasosDeUso.CUUsuario;
using LogicaAplicacion.InterfacesCU.ICUAtleta;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaAplicacion.InterfacesCU.ICUEvento;
using LogicaAplicacion.InterfacesCU.ICUPuntajeAtleta;
using LogicaAplicacion.InterfacesCU.ICUUsuario;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ObligatorioWebMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configurar la cadena de conexión (desde appsettings.json)
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");//DefaultConnection debe coincidir con el nombre designado en el JSON.

            // Registrar el DbContext en el contenedor de servicios
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();
            //Agregar servicios al container
            //REPOS
            builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
            builder.Services.AddScoped<IRepositorioAtleta, RepositorioAtleta>();
            builder.Services.AddScoped<IRepositorioDisciplina, RepositorioDisciplina>();
            builder.Services.AddScoped<IRepositorioEvento, RepositorioEvento>();
            builder.Services.AddScoped<IRepositorioAtleta, RepositorioAtleta>();
            builder.Services.AddScoped<IRepositorioPuntajeAtletas, RepositorioPuntajeAtletas>();
            builder.Services.AddScoped<IRepositorioAuditoria, RepositorioAuditoria>();


            //CASOS DE USO

            builder.Services.AddScoped<ICUAltaUsuario, CUAltaUsuario>();
            builder.Services.AddScoped<ICULoginUsuario, CULoginUsuario>();
            builder.Services.AddScoped<ICUListadoUsuario, CUListadoUsuario>();
            builder.Services.AddScoped<ICUEliminarUsuario, CUEliminarUsuario>();
            builder.Services.AddScoped<ICUEditarUsuario, CUEditarUsuario>();
            builder.Services.AddScoped<ICUListadoAtleta, CUListadoAtleta>();
            builder.Services.AddScoped<ICUAltaDisciplina, CUAltaDisciplina>();
            builder.Services.AddScoped<ICUListadoDisciplina, CUListadoDisciplina>();
            builder.Services.AddScoped<ICUEliminarDisciplina, CUEliminarDisciplina>();
            builder.Services.AddScoped<ICUListadoAsignarDisciplina, CUListadoAsignarDisciplina>();
            builder.Services.AddScoped<ICUAgregarDisciplinaAlAtleta, CUAgregarDisciplinaAlAtleta>();
            builder.Services.AddScoped<ICUAltaEvento, CUAltaEvento>();
            builder.Services.AddScoped<ICUListadoEvento, CUListadoEvento>();
            builder.Services.AddScoped<ICUPuntuarAtleta, CUPuntuarAtleta>();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();
            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}