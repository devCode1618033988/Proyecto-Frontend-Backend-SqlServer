
<div align="center" style=" padding: 20px; border-radius: 10px; border: 1px solid #e1e4e8;">

<h1 style="margin-bottom: 20px; color: #edf0f3ff;">Diagrama de secuencia - Endpoint Convertir</h1>

<img src="../Imagenes/Conversion.png" alt="Diagrama de secuencia login" style="max-width: 80%; height: auto; border: 1px solid #ddd; border-radius: 5px;">

<div style="margin-top: 20px; text-align: left; width: 80%;">

```csharp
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

```
</div>

</div>