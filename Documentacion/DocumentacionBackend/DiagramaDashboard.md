
<div align="center" style=" padding: 20px; border-radius: 10px; border: 1px solid #e1e4e8;">

<h1 style="margin-bottom: 20px; color: #edf0f3ff;">Diagrama de secuencia - Endpoint Dashboard</h1>

<img src="../Imagenes/Dashboard.png" alt="Diagrama de secuencia login" style="max-width: 80%; height: auto; border: 1px solid #ddd; border-radius: 5px;">

<div style="margin-top: 20px; text-align: left; width: 80%;">

```csharp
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

```
</div>

</div>