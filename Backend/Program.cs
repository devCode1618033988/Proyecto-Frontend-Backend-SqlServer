// ======================================================================================================================
//  Archivo: Program.cs
//  Carpeta: Backend
//  Namespace:
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//   Este archivo utiliza:
//    - Microsoft.EntityFrameworkCore: Entity Framework Core (EF Core)
//      es un mapeador de bases de datos de objetos moderno que permite 
//      crear una capa de acceso a datos limpia.
//    - Microsoft,AspNetCore.Authentication.JwtBearer: importar el espacio de nombres para el middleware de autenticación por token Web JSON (JWT) 
//    en aplicaciones ASP.NET Core, permitiendo validar estos tokens para asegurar APIs y servicios.
//     - System.IdentityModel.Tokens.Jwt:Importa las clases para crear y manipular JWT específicas del framework .NET
//      permite construir tokens JWT (JwtSecurityToken) escribirlos como string (JwtSecurityTokenHandler) etc.
//     - System.Text:Importa utilidades para trabajar con texto y codificacion
//     -App.Contexto:Importa el contexto de la Bd
//     -Servicios.ServicioJWT:Importa el servicio JWT 
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using App.Contexto;
using Servicios.ServicioJWT;
using Servicios.Convertir;
using Servicios.Subneteo;

//======================================================================================================================
//  Nombre clase: 
//  Atributos publicos: 
//  Metodos: 
//  Descripcion:
//     -El archivo Program.cs en ASP.NET Core es el punto de entrada principal de la aplicacion
//      donde se configura y se inicia el host web registrando servicios esenciales (logging, inyeccion de dependencias)
//      y definiendo la pipeline de middleware que maneja las solicitudes HTTP
//=======================================================================================================================

//==============Crea el builder de la aplicacion con la configuracion inicial============================================
var builder = WebApplication.CreateBuilder(args);

//==============Agrega controladores MVC al contenedor de dependencias====================================================
//==============y configura JSON para usar camelCase en las propiedades===================================================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

//=============Registra el servicio JWT====================================================================================
builder.Services.AddScoped<ServicioJwt>();
//=============Registra el convertir ====================================================================================
builder.Services.AddScoped<Convertir>();
//=============Registra el servicio subneteo====================================================================================
builder.Services.AddScoped<ServicioSubneteo>();

//============Configura Entity Framework Core con SQLServer===============================================================
builder.Services.AddDbContext<ContextoAppDB>(
    options=>options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection"))
);

//============Configura autenticacion JWT (JSON Web Tokens)=================================================================
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, //===============================Valida el emisor del token==============================
            ValidateAudience = true,//==============================Valida el destinatario==================================
            ValidateLifetime = true,//==============================Valida la expiracion====================================
            ValidateIssuerSigningKey = true,//======================Valida la firma=========================================
            ValidIssuer = builder.Configuration["Jwt:Issuer"],//====Emisor válido===========================================
            ValidAudience = builder.Configuration["Jwt:Audience"],//Destinatario valido=====================================
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)//Clave secreta====================================
            )
        };
    });

//=========Configura CORS para permitir peticiones desde el frontend=========================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000")//===========Permite solo este origen=================================
                  .AllowAnyHeader() //==============================Permite cualquier header=================================
                  .AllowAnyMethod();//==============================Permite cualquier metodo HTTP============================
        });
});
//========Agrega el servicio de autorización (para usar [Authorize])==========================================================
builder.Services.AddAuthorization();


//========Construye la aplicacion con todas las configuraciones anteriores====================================================
var app = builder.Build();
//========Middleware pipeline configurasion:Habilita CORS===================================================================== 
app.UseCors("AllowFrontend");

//=======Middleware de autenticacion (lee tokens JWT)=========================================================================
app.UseAuthentication();

//=======Middleware de autorizacion (verifica permisos)=======================================================================
app.UseAuthorization();

//=======Mapea los controladores a rutas======================================================================================
app.MapControllers();

//=======Inicia la aplicacion y escucha peticiones HTTP=======================================================================
app.Run();