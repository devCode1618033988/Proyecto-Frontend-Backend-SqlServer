// ======================================================================================================================
//  Archivo: Controlador.cs
//  Carpeta: Controladores
//  Namespace:
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//   Este archivo utiliza:
//    - Microsoft.AspNetCore.Mvc:es un completo marco de trabajo para compilar aplicaciones web
//      y API mediante el patrón de diseño Modelo-Vista-Controlador
//    - Microsoft.EntityFrameworkCore: Entity Framework Core (EF Core)
//      es un mapeador de bases de datos de objetos moderno que permite 
//      crear una capa de acceso a datos limpia.
//    -Microsoft.AspNetCore.Authorization:es el espacio de nombres en ASP.NET Core que proporciona las herramientas para controlar quien 
//    puede hacer qué en una aplicación, usando modelos de roles y políticas, permitiendo definir 
//    requisitos de acceso mediante atributos como [Authorize] para proteger controladores o páginas
//     - System.Security.Claims:Importa las clases para manejar claims (información sobre el usuario).
//     un claim es un dato incrustado en el token por ejemplo:Nombre del usuario (ClaimTypes.Name) Rol (ClaimTypes.Role)
//     - Modelos.Usuario: Importa el modelo Usuario con la informacion.
//     -App.Contexto:Importa el contexto del ORM
//     -Dtos.UsuarioLogindtos:Importa los datos a transferir en el login
//     -Dtos.UsuarioRegistroDtos:Importa los datos a transferir al registrarse
//     -Servicios.ServicioJWT:Importa el serviciojwt para generar tokens
//     -ApiController: atributo que se aplica a las clases de controlador para habilitar comportamientos 
//      y convenciones optimizados para la creación de APIs RESTful
//     -Route("api/auth"):se utiliza para definir la plantilla de URL para un controlador 
//      o un metodo de accion especifico dentro de una API web. 
// =======================================================================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Modelos.Usuario;
using Modelos.Conversion;
using Modelos.Subneteo;
using App.Contexto;
using Dtos.UsuarioLogindtos;
using Dtos.UsuarioRegistroDtos;
using Dtos.UsuarioActualizarDtos;
using Dtos.ConversionDtos;
using Dtos.SubneteoDtos;
using Servicios.ServicioJWT;
using Servicios.Convertir;
using Servicios.Subneteo;



[ApiController]
[Route("luznet/edu")]


public class Controlador : ControllerBase
{
//======================================================================================================================
//  Nombre clase: Controlador
//  Herencia:ControllerBase
//  Atributos privados: _contextodb,_configuracion,_serviciojwt
//  Constructor:
//  - Controlador(ContextoAppDB contextodb,IConfiguration configuracion,ServicioJwt serviciojwt): recibe el contexto del orm
//  la configuracion y el servicio jwt para inicialisarlo con las variables privadas
//  Metodos:
//  -public async Task<ActionResult>Login(UsuarioLoginDto loginDto):Metodo de forma asincrona que se utiliza para logear
//   a un usuario recibe como paramtro un archivo UsuarioLoginDto para poder comparar con la informacion que envia 
//   el cliente
//  - 
//  Descripcion:
//    -Es  el Controlador Base de la aplicacion.
//=======================================================================================================================

//=======================Atributos de la Clase Controlador=======f2eda7b679c94a198d211f0c5276b8ca==========================
//=========================================================================================================================
    private readonly ContextoAppDB _contextodb;
    private readonly IConfiguration _configuracion;
    private readonly ServicioJwt _serviciojwt;
    private readonly Convertir  _servicioconvertir;
      private readonly ServicioSubneteo _serviciosubneteo;
//=======================Constructor de la  Clase Controlador====f2eda7b679c94a198d211f0c5276b8ca==========================
//=========================================================================================================================
public Controlador(ContextoAppDB contextodb,IConfiguration configuracion,ServicioJwt serviciojwt,Convertir servicioconvertir,ServicioSubneteo serviciosubneteo )
    {
        _contextodb = contextodb;
        _configuracion = configuracion;
        _serviciojwt = serviciojwt;
        _servicioconvertir = servicioconvertir;
        _serviciosubneteo = serviciosubneteo;

    }
//=======================Metodos de la Clase Controlador=========f2eda7b679c94a198d211f0c5276b8ca==========================
//=========================================================================================================================

//========================Metodo Login o End Point Login Publico ==========================================================
[HttpPost("login")]//en ASP.NET es un atributo de ruta que indica que un metodo de controlador============================ 
// especifico manejara solicitudes HTTP POST dirigidas a la URL login====================================================== 
// login permitiendo al servidor precesar credenciales de usuario para iniciar sesion.=====================================
//Funcion asyncrona Login que recibe com oparametro un Dto UsuarioLoginDto=================================================
public async Task<ActionResult<Usuario>>Login(UsuarioLoginDto loginDto)
    {
//======================1.-Validacion del dto UsuarioLoginDto===============================================================
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
//==================2.-Espera respuesta asyncrona de la primer coincidencia que tnga con el correo en la bd=================
        var usuario = await _contextodb.Usuarios.FirstOrDefaultAsync(u=>u.Correo==loginDto.Correo);

//==================3.-Condicional de autenticacion==========================================================================

        if(usuario == null || !usuario.VerificacionPassword(loginDto.PasswordHash!))
        {
//==================-Si el usuario es ub onjeto vacio o el hash de la ========================================================
//==================contraseña no coincide denegar acceso y retornar credenciales invalidas===================================
            return Unauthorized(new{message="Credenciales invalidas"});
        }
        else
        {
//==================-Caso contrario se genera el token a tarves del ===========================================================
//===================metodo GenerarTokenJWT que se encuentra en el ServicioJwt ================================================
            var token = _serviciojwt.GenerarTokenJWT(usuario);
//==================-Y retorna la respuesta en un objeto Json con  token,alias,id==============================================
            return Ok(new
            {
                token =token,
                alias = usuario.Alias,
                id=usuario.Id
            });
        }
    }


//========================Metodo Registro o End Point Registrar Publico=========================================================

   /*###########funcion asyncrona llamada Registro que recibe como el archivo UsuarioLoginDto y se
   realiza una peticion post el endpoit registrar       ##########################*/


 [HttpPost("registrar")]//en ASP.NET es un atributo de ruta que indica que un metodo de controlador============================ 
// especifico manejara solicitudes HTTP POST dirigidas a la URL registrar======================================================
//Funcion asyncrona registro que recibe como parametro un Dto UsuarioRegistrodto=============================================== 
 public async Task<ActionResult<Usuario>> Registro(UsuarioRegistrodto registroDto){

///===============1.-Se valida si el modelo recibido loginDto es valido========================================================
    if(!ModelState.IsValid){
        return BadRequest(ModelState);
    }

//=================2.-Verifica si el correo y alias ya existen en la bd=========================================================
bool usuarioExiste = await _contextodb.Usuarios.AnyAsync(u=>u.Correo==registroDto.Correo || u.Alias == registroDto.Alias);

if(usuarioExiste){
//=================Si el usuario existe retorna un mensaje de correo o alias ya registrado======================================
    return BadRequest(new{mesaage="el correo o alias ya esta registrado"});
}

//=================3.-Crea el nuevo objeto Usuario===============================================================================
else{
    var NuevoUsuario= new Usuario{
        Nombre=registroDto.Nombre!,
        Apellido=registroDto.Apellido!,
        Alias=registroDto.Alias!,
        Correo=registroDto.Correo!
    };
//================y hashea la contraseña==========================================================================================

    NuevoUsuario.SetPassword(registroDto.Password!);

//===============4.-Guarda el usuario en la base de datos=========================================================================
    _contextodb.Usuarios.Add(NuevoUsuario);

    await _contextodb.SaveChangesAsync();

//===============5.-Retorna La respuesta con mensaje Usuario registrado con exito + id + alias====================================
    return CreatedAtAction(
        nameof(Login),
        new{
            message = "Usuario registrado con exito",
            id=NuevoUsuario.Id,
            alias=NuevoUsuario.Alias
        }
    );

}
 }

 ////========================Metodo Dashboard o End Point dashboard Privado=========================================================
    [Authorize] // Protege esta ruta y verifica que el token sea válido=============================================================
    [HttpGet("dashboard")]//en ASP.NET es un atributo de ruta que indica que un metodo de controlador=============================== 
// especifico manejara solicitudes HTTP GET dirigidas a la URL dashboard============================================================
//Funcion Dashboard que atraves de estar logueado retorna un mensaje de bienvenida con su alias personal del usuario================ 
    public ActionResult<Usuario> Dashboard()
    {
        
//==========================extrae de los claims el alias y lo guarda en la variable================================================
        var alias = User.Claims.FirstOrDefault(c => c.Type == "alias")?.Value
                    ?? User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value
                    ?? "Usuario"; 
//==========================retorna mensaje de bienvenida con el alias de usuario===================================================
        return Ok(new 
        { 
            message = $"Hola Bienvenido {alias} a tu dashboard de trabajo." 
        });
    }


//===========================Metodo Perfil o End Point Perfil Privado==============================================================
[Authorize] // Protege esta ruta y verifica que el token sea válido================================================================
[HttpGet("perfil")]//en ASP.NET es un atributo de ruta que indica que un metodo de controlador=====================================
// especifico manejara solicitudes HTTP GET dirigidas a la URL perfil==============================================================
//Funcion asincrona perfil que atraves de estar logueado retorna los datos del usuario en su perfil================================ 
public async Task<ActionResult<Usuario>> Perfil()
{
//==========================Obtiene el id del usuario atraves del token=============================================================
    var idClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
//=Si el id extraido del token es null vacio o al verificar la varble en memoria con out existe un error al converit retorna errror==
    if (idClaim == null || !int.TryParse(idClaim, out int usuarioId))
        return Unauthorized("Token no contiene el ID de usuario o es inválido.");

//==========================Busqueda en la base de datos=============================================================================
//==========================Se crea una variable usuario del tipo asincrona que se conecta al ORM ===================================
    var usuario = await _contextodb.Usuarios
//==========================Filtramos los registros con la clausula Where en Linq====================================================
        .Where(u => u.Id == usuarioId) 
//==========================Con la clausula Select en Linq se construye el objeto con id,alias,nombre,apellido,correo=================
        .Select(u => new {
            id = u.Id,
            Alias = u.Alias,
            Nombre = u.Nombre,
            Apellido = u.Apellido,
            Correo = u.Correo
        })
//Metodo de ejecucion asincrono que materializa la consulta y devuelve el primer elemento que cumpla la condicion o null si no hay ninguno.
        .FirstOrDefaultAsync();
//=======================Si usuario es null retorna usuario no encontrado==============================================================
    if (usuario == null)
        return NotFound("Usuario no encontrado");
//=======================Retorna el objeto usuario=====================================================================================
    return Ok(usuario);
}

//===========================Metodo Actualizar o End Point Perfil Privado==========================================================
[Authorize] // Protege esta ruta y verifica que el token sea valido================================================================
[HttpPut("actualizar/{id}")]//en ASP.NET es un atributo de ruta que indica que un metodo de controlador============================
// especifico manejara solicitudes HTTP PUT dirigidas a la URL actualizar y recibe parametro id====================================
//Funcion asincrona Actualizar que atraves de estar logeado el usuario puede actualizar su  perfil================================= 

public async Task<ActionResult<Usuario>> Actualizar(int id,UsuarioActualizarDto actualizarDto)
    {
//========================Se valida si el modelo recibido UsuarioActualizarDto es valido============================================
     if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }  

//======================Buscamos dentro de la base de datos si existe el usuario=====================================================
//======================FindAsync(id) es un metodo de Entity Framework Core que busca una entidad por su clave primaria==============
        var usuario = await _contextodb.Usuarios.FindAsync(id);
//======================Si el usuario es null vacio retorna Usuario con id no encontrado=============================================
        if (usuario == null)
        {
            return NotFound(new {message=$"Usuario con Id :{id} no encontrado"});
        }
//======================Busca entre los claims del usuario el que tiene el tipo NameIdentifier normalmente el ID======================
        string? usuarioIdToken = User.Claims.FirstOrDefault(c=>c.Type==ClaimTypes.NameIdentifier)?.Value;
//======================Si el Idusuario es null o si el ID del token es diferente del ID recibido en el parametro id retorna error====
        if(usuarioIdToken == null || usuarioIdToken != id.ToString())
        {
            return Forbid("404");
        }
//=====================Verificamos si  alias o correo ya existe en otro usuario==========================================================
     bool AliasOCorreoExiste = await _contextodb.Usuarios.AnyAsync(u=>(u.Correo==actualizarDto.Correo || u.Alias==actualizarDto.Alias)&&u.Id!=id);
//=====================Si el alias o el correo existe retorna el alias o correo ya esta en uso ===========================================
        if (AliasOCorreoExiste)
        {
            return BadRequest(new {message="El correo o alias ya esta en uso por otra cuenta"});
        }

//=====================Se actualizan los datos proporcionados==============================================================================

        if (!string.IsNullOrEmpty(actualizarDto.Nombre)){
        usuario.Nombre = actualizarDto.Nombre;
        }
    
             if (!string.IsNullOrEmpty(actualizarDto.Apellido)){
        usuario.Apellido = actualizarDto.Apellido;
        }
       
             if (!string.IsNullOrEmpty(actualizarDto.Alias)){
        usuario.Alias = actualizarDto.Alias;
        }
     
             if (!string.IsNullOrEmpty(actualizarDto.Correo)){
        usuario.Correo = actualizarDto.Correo;
        }
     
             if (!string.IsNullOrEmpty(actualizarDto.NuevoPassword)){
        usuario.SetPassword(actualizarDto.NuevoPassword);
        }
     

 //==================Guardamos los cambios en la bd===========================================================================================
                  await _contextodb.SaveChangesAsync();
 //==================Se genera un nuevo token==================================================================================================
         string nuevoToken = _serviciojwt.GenerarTokenJWT(usuario);
 //==================Se retorna un nuevo token y un mensaje de usuario actualizado correctamente ==============================================
         return Ok(new {
        message = "Usuario actualizado correctamente",
        token = nuevoToken
    });
    }


//===========================Metodo Borrar o End Point Borrar Privado===========================================================================

[Authorize] // protege esta ruta y verifica que el token sea válido
[HttpDelete("borrar/{id}")]//en ASP.NET es un atributo de ruta que indica que un metodo de controlador==========================================
// especifico manejara solicitudes HTTP PUT dirigidas a la URL borrar y recibe parametro id=====================================================
//Funcion asincrona Borrar que atraves de estar logeado el usuario puede borrar su  cuenta======================================================
public async Task<ActionResult<Usuario>> Borrar(int id)
{
//============================Validacion de Id que sea un numero entero positivo si no retorna Id usuario invalido==============================
    if (id <= 0)
    {
        return BadRequest(new { message = "ID de usuario inválido" });
    }

//============================Obtiene el id del usuario a traves del metdo FirstOrDefault que devuelve primer coincidencia en los Claims=========
//============================del usuario========================================================================================================= 
    var usuarioIdToken = User.Claims
        .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

//============================Busca al usuario en la base de datos usando el id FindAsync materializa la busqueda asincrona por el id==============
    var usuario = await _contextodb.Usuarios.FindAsync(id);

//===========================Si el usuario no existe retorna error==================================================================================
    if (usuario == null)
    {
        return NotFound(new { message = $"Usuario con ID {id} no encontrado" });
    }

//===========================Se borra de la bd=======================================================================================================
    _contextodb.Usuarios.Remove(usuario);

//===========================Guarda los cambios en la bd=============================================================================================
    await _contextodb.SaveChangesAsync();

//===========================Retorna mensaje de usuario eleiminado con exito=========================================================================
    return Ok(new { message = "Usuario eliminado con éxito" });
}

//===========================Metodo Convertir o End Point convertir Privado===========================================================================
[Authorize]// protege esta ruta y verifica que el token sea válido
[HttpPost("convertir")]//en ASP.NET es un atributo de ruta que indica que un metodo de controlador====================================================
// especifico manejara solicitudes HTTP POST dirigidas a la URL convertir ============================================================================
//Funcion asincrona CrearConversion que atraves de estar logeado el usuario puede realizar conversiones de unidades de almacenamiento=================
public async Task<ActionResult<Usuario>> CrearConversion(ConversionCrearDto dto)
{
//========================Se valida si el modelo recibido UsuarioActualizarDto es valido==============================================================
          if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

//======================Busca entre los claims del usuario el que tiene el tipo NameIdentifier normalmente el ID=======================================
            string? usuarioIdToken = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
//======================Si el Idusuario es null o si el ID del token es diferente del ID recibido en el parametro id retorna error=====================
           if (usuarioIdToken == null)
            return StatusCode(403, new { message = "Acceso denegado. Token de usuario no válido o faltante." }); 
//======================El Id del usuario se convierte a entero=========================================================================================
            int usuarioId = int.Parse(usuarioIdToken);

//======================Se crea la conversion con el dto ConversionCrearDto=============================================================================
            double resultado;

            try
            {
                resultado = _servicioconvertir.ConvertirUnidades(
                    dto.Cantidad,
                    dto.UnidadOriginal,
                    dto.UnidadAConvertir
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

//=====================Se guarda conversion en la base de datos mediante el modelo Conversion=============================================================
            var conversion = new Conversion
            {
                UsuarioId = usuarioId,
                Cantidad = dto.Cantidad,
                UnidadOriginal = dto.UnidadOriginal,
                UnidadAConvertir = dto.UnidadAConvertir,
                Resultado = resultado
            };

            _contextodb.Conversiones.Add(conversion);
            await _contextodb.SaveChangesAsync();

//=====================Se construye la respuesta con el Dto ConversionRespuestaDto=========================================================================
            var respuesta = new ConversionRespuestaDto
            {
                Id = conversion.Id,
                Cantidad = conversion.Cantidad,
                UnidadOriginal = conversion.UnidadOriginal,
                UnidadAConvertir = conversion.UnidadAConvertir,
                Resultado = conversion.Resultado
            };
//=====================Se retorna la respuesta===============================================================================================================
            return Ok(respuesta);
        }
 //===========================Metodo CSubneteo o End Point subneteo Privado==================================================================================

  [Authorize]// protege esta ruta y verifica que el token sea válido
  [HttpPost("subneteo")]//en ASP.NET es un atributo de ruta que indica que un metodo de controlador====================================================
// especifico manejara solicitudes HTTP POST dirigidas a la URL convertir ============================================================================
//Funcion asincrona CrearSubneteo que atraves de estar logeado el usuario puede realizar subneteos===================================================
    public async Task<ActionResult<Usuario>> CrearSubneteo( SubneteoCrearDto dto)
    {
//========================Se valida si el modelo recibido UsuarioActualizarDto es valido==============================================================
          if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

//======================Busca entre los claims del usuario el que tiene el tipo NameIdentifier normalmente el ID=======================================
       var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
//======================Se valida si el CIDR es del tipo entero========================================================================================
    if (!int.TryParse(dto.CIDR, out var cidr))
        return BadRequest("El CIDR debe ser un número como: 8, 16, 24, 30, etc.");
//======================Se ejecuta el servicio de subneteo calcular====================================================================================
    var (host, broadcast, rango) = _serviciosubneteo.Calcular(dto.Ip, cidr);

//======================Se crea el objeto Subneteo=====================================================================================================
        var subnet = new Subneteo
        {
            UsuarioId = userId,
            Ip = dto.Ip,
            CIDR = dto.CIDR,
            NumeroSubredes = dto.NumeroSubredes,
            Host = host,
            Broadcast = broadcast,
            RangoNumericoIpUsables = rango
        };
//======================Se guarda en la base de datos===================================================================================================
        _contextodb.Subneteos.Add(subnet);
        await _contextodb.SaveChangesAsync();
//=======================Se retorna objeto con sus diferentes propiedades================================================================================
        return Ok(new {
            subnet.Id,
            subnet.Host,
            subnet.Broadcast,
            subnet.RangoNumericoIpUsables
        });
    }


//===========================Metodo Buscar o End Point buscar Privado==================================================================================

[Authorize]// protege esta ruta y verifica que el token sea válido
[HttpGet("buscar")]//en ASP.NET es un atributo de ruta que indica que un metodo de controlador====================================================
// especifico manejara solicitudes HTTP GET dirigidas a la URL buscar ============================================================================
//Funcion asincrona ObtenerHistorial que atraves de estar logeado el usuario puede realizar buscar=================================================
public async Task<ActionResult<Usuario>> ObtenerHistorial(string tipo)
{
//======================Busca entre los claims del usuario el que tiene el tipo NameIdentifier normalmente el ID=======================================
    string? usuarioIdToken = User.Claims
        .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
//======================Si el Idusuario es null o si el ID del token es diferente del ID recibido en el parametro id retorna error=====================
    if (usuarioIdToken == null)
    {
        return StatusCode(403, new { message = "Acceso denegado. Token de usuario no válido o faltante." }); 
    }
//=======================Se convierte de string a int===================================================================================================
    int usuarioId = int.Parse(usuarioIdToken);

//========================Normaliza el string============================================================================================================
    string tipoNormalizado = tipo.ToLowerInvariant();
    
//========================Si el tipo a buscar es conversiones============================================================================================
    if (tipoNormalizado == "conversiones")
    {
//========================Se realiza consulta asincrona a la base de datos para obtener conversiones del usuario=========================================
        var conversiones = await _contextodb.Conversiones
            .Where(c => c.UsuarioId == usuarioId)
            .OrderByDescending(c => c.Id)
            .Select(c => new 
            {
                Id = c.Id,
                Tipo = "Conversion", 
                Cantidad = c.Cantidad,
                UnidadOriginal = c.UnidadOriginal,
                UnidadAConvertir = c.UnidadAConvertir,
                Resultado = c.Resultado
            })
//=========================Ejecuta la consulta============================================================================================================ 
            .ToListAsync();
//=========================Retorna error si no hay conversiones===========================================================================================
        if (!conversiones.Any())
        {
            return NotFound(new { message = "No se encontraron conversiones para este usuario." });
        }
//=========================Retorna el objeto con la lista de conversiones en formato json=================================================================
        return Ok(conversiones);
    }
//=========================Si el tipo a buscar es subneteo================================================================================================
    else if (tipoNormalizado == "subneteos")
    {
//=========================Se realiza consulta asincrona a la base de datos para obtener subneteos del usuario============================================
        var subneteos = await _contextodb.Subneteos
            .Where(s => s.UsuarioId == usuarioId)
            .OrderByDescending(s => s.Id)
            .Select(s => new 
            {
                Id = s.Id,
                Tipo = "Subneteo",
                Ip = s.Ip,
                CIDR = s.CIDR,
                Host = s.Host,
                Broadcast = s.Broadcast,
                RangoNumericoIpUsables = s.RangoNumericoIpUsables
            })
//=========================Ejecuta la consulta============================================================================================================= 
            .ToListAsync();
//=========================Retorna error si no hay subneteos===============================================================================================
        if (!subneteos.Any())
        {
            return NotFound(new { message = "No se encontraron subneteos para este usuario." });
        }
//=========================Retorna el objeto con la lista de subneteos en formato json=====================================================================
        return Ok(subneteos);
    }
    else
    {
//=========================Caso por defecto retorna error general===========================================================================================
        return BadRequest(new { message = "Tipo de historial no válido. Intenta con 'conversiones' o 'subneteos'." });
    }
} 
}