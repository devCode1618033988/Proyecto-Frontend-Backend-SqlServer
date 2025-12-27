
<div align="center" style=" padding: 20px; border-radius: 10px; border: 1px solid #e1e4e8;">

<h1 style="margin-bottom: 20px; color: #edf0f3ff;">Diagrama de secuencia - Endpoint Subneteo</h1>

<img src="../Imagenes/Subneteo.png" alt="Diagrama de secuencia login" style="max-width: 80%; height: auto; border: 1px solid #ddd; border-radius: 5px;">

<div style="margin-top: 20px; text-align: left; width: 80%;">

```csharp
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


```
</div>

</div>