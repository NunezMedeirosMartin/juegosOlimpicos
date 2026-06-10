using LogicaAccesoDatos.Repositorios;
using LogicaAccesoDatos;
using LogicaAplicacion.CasosDeUso.CUEvento;
using LogicaAplicacion.InterfacesCU.ICUEvento;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using LogicaAplicacion.CasosDeUso.CUAtleta;
using LogicaAplicacion.CasosDeUso.CUDisciplina;
using LogicaAplicacion.CasosDeUso.CUPuntajeAtleta;
using LogicaAplicacion.CasosDeUso.CUUsuario;
using LogicaAplicacion.InterfacesCU.ICUAtleta;
using LogicaAplicacion.InterfacesCU.ICUDisciplina;
using LogicaAplicacion.InterfacesCU.ICUPuntajeAtleta;
using LogicaAplicacion.InterfacesCU.ICUUsuario;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);






       //NUEVO PROBANDO

        // Registrar servicios necesarios
        builder.Services.AddDistributedMemoryCache(); // Usar memoria local para la sesión
        builder.Services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);  // Configurar el tiempo de inactividad
            options.Cookie.HttpOnly = true;                  // Solo accesible desde el servidor
            options.Cookie.IsEssential = true;              // Necesario para el cumplimiento de la normativa GDPR
        });

        // Otros servicios, como los controladores
       

        //HASTA ACA










        //NUEVO

        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        //inyectar los servicios necesarios para la autenticación
        var clave = "UTzl^7yPl$5xrT6&{7RZCSG&O42MEK-89$CW1XXRrN(>XqIp{W4s2S5$>KT$6CG!2M]'ZlrqH-t%eI4.X9W~u#qO+oX£+[?7QDAa";
        var claveEncriptada = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave));

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(opt =>
        {
            opt.TokenValidationParameters = new TokenValidationParameters
            {
                //Definir las verificaciones a realizar
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = true,

                IssuerSigningKey = claveEncriptada
            };

        });

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "API con JWT", Version = "v1" });

            // Definir el esquema de seguridad JWT para Swagger
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Ingrese 'Bearer' [espacio] y luego el token JWT en el campo de texto. \n\nEjemplo: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9\""
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
        });


        //JWT BEARER






        // Configurar la cadena de conexión (desde appsettings.json)
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

        // Registrar el DbContext en el contenedor de servicios
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Add services to the container.

        // Configurar los controladores para manejar ciclos de referencia
        builder.Services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
        });

        // Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

      
        

      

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
        //builder.Services.AddScoped<IRepositorioProducto, RepositorioProducto>();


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
        builder.Services.AddScoped<ICUObtenerDisciplina, CUObtenerDisciplina>();
        builder.Services.AddScoped<ICUEditarDisciplina, CUEditarDisciplina>();




        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

 

        app.UseAuthentication();   //NUEVO

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
