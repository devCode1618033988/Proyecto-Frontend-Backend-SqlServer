// ======================================================================================================================
//  Archivo: Usuario.cs
//  Carpeta: Modelos
//  Namespace: Modelos.Usuario
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//  Descripcion archivo:
//   Modelo de la conversion del usuario utilizado para Entity Framework.
//   Este archivo utiliza:
//     - Modelos:Usuario.
// =======================================================================================================================
namespace Modelos.Conversion
{
    using Modelos.Usuario;
   public class Conversion
{  
//======================================================================================================================
//  Nombre clase: Conversion
//  Atributos publicos: Id,UsuarioId,Cantidad,UnidadOriginal,UnidadAConvertir,Resultado
//  Metodos:sin metodos
//  Descripcion:
//  -Modelo de usuario utilizado para Entity Framework.
//   Objeto Usuario    public Usuario Usuario
//=======================================================================================================================
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public double Cantidad { get; set; }
    public string UnidadOriginal { get; set; } = "";
    public string UnidadAConvertir { get; set; } = "";
    public double Resultado { get; set; }
    public Usuario? Usuario { get; set; }
} 
}
