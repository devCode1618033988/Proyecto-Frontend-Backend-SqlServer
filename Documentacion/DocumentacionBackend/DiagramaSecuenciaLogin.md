
<div align="center" style=" padding: 20px; border-radius: 10px; border: 1px solid #e1e4e8;">

<h1 style="margin-bottom: 20px; color: #edf0f3ff;">Diagrama de secuencia - Endpoint Login</h1>

<img src="../Imagenes/login.png" alt="Diagrama de secuencia login" style="max-width: 80%; height: auto; border: 1px solid #ddd; border-radius: 5px;">

<div style="margin-top: 20px; text-align: left; width: 80%;">

```csharp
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
```
</div>

</div>