
<div align="center" style=" padding: 20px; border-radius: 10px; border: 1px solid #e1e4e8;">

<h1 style="margin-bottom: 20px; color: #edf0f3ff;">Diagrama de secuencia - Endpoint Registrar</h1>

<img src="../Imagenes/Registrar.png" alt="Diagrama de secuencia login" style="max-width: 80%; height: auto; border: 1px solid #ddd; border-radius: 5px;">

<div style="margin-top: 20px; text-align: left; width: 80%;">

```csharp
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

```
</div>

</div>