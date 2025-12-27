// ======================================================================================================================
//  Archivo: UsuarioActualizarDto.cs
//  Carpeta: Dtos
//  Namespace: Dtos.UsuarioActualizarDtos
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//  Descripcion archivo:
//   Modelo de usuario utilizado para Entity Framework.
//   Este archivo utiliza:
//     - System.ComponentModel.DataAnnotations: Para validaciones automáticas (como [Required], [StringLength]) atributos.
// =======================================================================================================================

using System.ComponentModel.DataAnnotations;
namespace  Dtos.UsuarioActualizarDtos
{
    public class UsuarioActualizarDto{   
//======================================================================================================================
//  Nombre clase: UsuarioActualizarDto
//  Atributos publicos: Nombre,Apellido,Alias,Correo,NuevoPassword
//  Metodos:sin metodos
//  Descripcion clase:
//     -Mover datos de forma eficiente y segura entre capas de la aplicacion
//      en este caso solamente transfiere variables solo para actualizacion de usuario
//      como Nombre,Apellido,Alias,Correo,NuevoPassword
//=======================================================================================================================
    [MaxLength(50)]
    public string? Nombre{get;set;} 
    [MaxLength(50)]
    public string? Apellido{get;set;}
    [MaxLength(50)]
    public string? Alias{get;set;}
   
    public string? Correo{get;set;}
    public string NuevoPassword{get;set;}="";
   }
}