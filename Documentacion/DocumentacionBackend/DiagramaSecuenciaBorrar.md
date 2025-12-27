
<div align="center" style=" padding: 20px; border-radius: 10px; border: 1px solid #e1e4e8;">

<h1 style="margin-bottom: 20px; color: #edf0f3ff;">Diagrama de secuencia - Endpoint Borrar</h1>

<img src="../Imagenes/Borrar.png" alt="Diagrama de secuencia login" style="max-width: 80%; height: auto; border: 1px solid #ddd; border-radius: 5px;">

<div style="margin-top: 20px; text-align: left; width: 80%;">

```csharp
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

```
</div>

</div>