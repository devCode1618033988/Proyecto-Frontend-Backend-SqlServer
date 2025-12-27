// ======================================================================================================================
//  Archivo: ServicioJwt.cs
//  Carpeta: Servicios
//  Namespace: Servicios.ServicioJWT
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//   Este archivo utiliza:
//     - Microsoft.IdentityModel.Tokens: Importa las clases relacionadas con tokens de seguridad.
//     - Modelos.Usuario: Importa el modelo Usuario con la informacion.
//     - System.IdentityModel.Tokens.Jwt:Importa las clases para crear y manipular JWT específicas del framework .NET
//      permite construir tokens JWT (JwtSecurityToken) escribirlos como string (JwtSecurityTokenHandler) etc.
//     - System.Security.Claims:Importa las clases para manejar claims (información sobre el usuario).
//     un claim es un dato incrustado en el token por ejemplo:Nombre del usuario (ClaimTypes.Name) Rol (ClaimTypes.Role)
//     - System.Text:Importa utilidades para trabajar con texto y codificacion
// =======================================================================================================================
namespace Servicios.ServicioJWT
{
    using Microsoft.IdentityModel.Tokens;
    using Modelos.Usuario;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Text;

//======================================================================================================================
//  Nombre clase: ServicioJwt
//  Atributo privado: _configuracion
//  Constructor:
//  - ServicioJwt(IConfiguration configuracion):recibe la configuracion por inyeccion de dependencias
//  ASP.NEt crea una instancia de esta clase y pasa la configuracion automaticamente
//  Metodos:
//  -GenerarTokenJWT(Usuario usuario):recibe un objeto usuario con la informacion del usuario autenticado
//   para generar un token  y retornar el token
//  - 
//  Descripcion:
//    -Es  ServicioJwt sirve para generar token de autenticacion.
//=======================================================================================================================

    public class ServicioJwt
    {
//=======================Atributos de la Clase ServicioJwt=======f2eda7b679c94a198d211f0c5276b8ca==========================
//=========================================================================================================================
        private readonly IConfiguration _configuracion;
//=======================Constructor de la  Clase ServicioJWt====f2eda7b679c94a198d211f0c5276b8ca==========================
//=========================================================================================================================
        public ServicioJwt(IConfiguration configuracion)
        {
            _configuracion = configuracion;
        }

//=======================Metodo de la Clase ServicioJwt==========f2eda7b679c94a198d211f0c5276b8ca==========================
//========================================================================================================================= 

public string GenerarTokenJWT(Usuario usuario)
        {
            
//==================1.-Crear la clave de seguridad simetrica===============================================================
//==================AymmetricSecurityKey: clave que usa el mismo secreto para firmar y verificar===========================
//==================Encoding.UTF8.GetBytes: convierte el string de la clave a bytes========================================
//================== _configuracion["Jwt:Key"]: obtiene la clave secreta desde appsettings.json============================
//================== !: Operador null-forgiving (asegura que no es null)===================================================
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuracion["Jwt:Key"]!)
            );

//==================2.-Crear las credenciales de firma=====================================================================
//==================SigningCredentials: Combina la clave con el algoritmo de hash==========================================
//==================SecurityAlgorithms.HmacSha256: Algoritmo HMAC con SHA-256==============================================
//==================Esto asegura que el token no pueda ser alterado========================================================

            var credenciales = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

//==================3.-Definir los claims del usuario=======================================================================
//==========================================================================================================================
  var claims = new[] {
//=================Claim estandar: Subject (asunto) - ID unico del usuario==================================================
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                
//================Claim estandar: JWT ID - Identificador unico para este token especifico===================================
//================ Guid.NewGuid() genera un identificador unico global======================================================
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

//================CLAIM IMPORTANTE PARA IDENTIFICAR AL USUARIO==============================================================
//================Claim de tipo Name - Usualmente contiene el nombre del usuario============================================
                new Claim(ClaimTypes.Name, usuario.Correo!),  

//=================Claim de tipo Email - Direccion de correo electronico del usuario========================================
                new Claim(ClaimTypes.Email, usuario.Correo!),
                
//=================Claim personalizado: "alias" - Nombre de usuario o apodo=================================================
//==========================================================================================================================
                 new Claim("alias", usuario.Alias!),
            };
//==================4.-Configurar el descriptor del token (toda la informacion del token)===================================
            var descriptor = new SecurityTokenDescriptor
            {
//=================Subject: La identidad principal (contiene todos los claims)==============================================
                Subject = new ClaimsIdentity(claims),
                
//=================Expires: Fecha de expiracion del token=================================================================== 
//=================DateTime.UtcNow: Hora actual en UTC (independiente de zona horaria)======================================
                Expires = DateTime.UtcNow.AddHours(48),
                
//=================Issuer: Quien emite el token (tu aplicacion)==============================================================
//=================Se obtiene de la configuracion: Jwt:Issuer en appsettings.json============================================
                Issuer = _configuracion["Jwt:Issuer"],
                
//=================Audience: Para quien es el token (quien debe aceptarlo)====================================================
//=================Se obtiene de la configuracion: Jwt:Audience en appsettings.json===========================================
                Audience = _configuracion["Jwt:Audience"],
                
//=================SigningCredentials: Las credenciales para firmar el token==================================================
//============================================================================================================================
                SigningCredentials = credenciales
            };

//==================5: Crear y escribir el token===============================================================================
//==================JwtSecurityTokenHandler: Clase que maneja la creacion y validacion de tokens===============================
            var handler = new JwtSecurityTokenHandler();
            
//==================CreateToken: Genera el token JWT usando el descriptor=======================================================
            var token = handler.CreateToken(descriptor);
            
//===================WriteToken: Convierte el token a su representacion string (formato JWT compacto) y lo retorna==============
            return handler.WriteToken(token);}
    }
}