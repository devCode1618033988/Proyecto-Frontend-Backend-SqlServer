
<div align="center" style=" padding: 20px; border-radius: 10px; border: 1px solid #e1e4e8;">

<h1 style="margin-bottom: 20px; color: #edf0f3ff;">Diagrama de secuencia - Endpoint Perfil</h1>

<img src="../Imagenes/Perfil.png" alt="Diagrama de secuencia login" style="max-width: 80%; height: auto; border: 1px solid #ddd; border-radius: 5px;">

<div style="margin-top: 20px; text-align: left; width: 80%;">

```csharp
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

```
</div>

</div>