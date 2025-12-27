
<div align="center" style=" padding: 20px; border-radius: 10px; border: 1px solid #e1e4e8;">

<h1 style="margin-bottom: 20px; color: #edf0f3ff;">Diagrama de secuencia - Endpoint Actualizar</h1>

<img src="../Imagenes/Actualizar.png" alt="Diagrama de secuencia login" style="max-width: 80%; height: auto; border: 1px solid #ddd; border-radius: 5px;">

<div style="margin-top: 20px; text-align: left; width: 80%;">

```csharp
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

```
</div>

</div>