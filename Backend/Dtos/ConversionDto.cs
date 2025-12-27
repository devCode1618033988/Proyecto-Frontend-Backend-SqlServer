// ======================================================================================================================
//  Archivo: ConversionDto.cs
//  Carpeta: Dtos
//  Namespace: Dtos.UsuarioActualizarDtos
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//  Descripcion archivo:
//   Modelo de conversion utilizado para Entity Framework.
//   Este archivo utiliza:
// =======================================================================================================================

namespace Dtos.ConversionDtos
{
//======================================================================================================================
//  Nombre clase: ConversionCrearDto
//  Atributos publicos: Cantidad,UnidadOriginal,UnidadAConvertir
//  Metodos:sin metodos
//  Descripcion clase:
//     -Mover datos de forma eficiente y segura entre capas de la aplicacion
//      en este caso solamente transfiere variables solo para crear la conversion de unidades
//      de almacenamiento
//=======================================================================================================================
public class ConversionCrearDto
{
    public double Cantidad { get; set; }
    public string UnidadOriginal { get; set; } = "";
    public string UnidadAConvertir { get; set; } = "";
}

//======================================================================================================================
//  Nombre clase: ConversionRespuestaDto
//  Atributos publicos: Id,Cantidad,UnidadOriginal,UnidadAConvertir,Resultado
//  Metodos:sin metodos
//  Descripcion clase:
//     -Mover datos de forma eficiente y segura entre capas de la aplicacion
//      en este caso solamente transfiere variables solo para resultado de conversion de unidades
//      de almacenamiento
//=======================================================================================================================
public class ConversionRespuestaDto
{
    public int Id { get; set; }
    public double Cantidad { get; set; }
    public string UnidadOriginal { get; set; } = "";
    public string UnidadAConvertir { get; set; } = "";
    public double Resultado { get; set; }
}

}