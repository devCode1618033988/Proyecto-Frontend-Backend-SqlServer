
<div align="center" style=" padding: 20px; border-radius: 10px; border: 1px solid #e1e4e8;">

<h1 style="margin-bottom: 20px; color: #edf0f3ff;">Diagrama de secuencia - Endpoint Buscar</h1>

<img src="../Imagenes/Buscar.png" alt="Diagrama de secuencia login" style="max-width: 80%; height: auto; border: 1px solid #ddd; border-radius: 5px;">

<div style="margin-top: 20px; text-align: left; width: 80%;">

```csharp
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

```
</div>

</div>