// ======================================================================================================================
//  Archivo: UsuarioRegistroDto.cs
//  Carpeta: Dtos
//  Namespace: Dtos.UsuarioRegistroDtos
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//  Descripcion archivo:
//   Modelo de usuario utilizado para Entity Framework.
//   Este archivo utiliza:
//     - System.ComponentModel.DataAnnotations: Para validaciones automáticas (como [Required], [StringLength]) atributos.
// =======================================================================================================================


using System.ComponentModel.DataAnnotations;

namespace Dtos.UsuarioRegistroDtos
{
//======================================================================================================================
//  Nombre clase: UsuarioRegistroDto
//  Atributos publicos: Nombre,Apellido,Alias,Correo,Password
//  Metodos:sin metodos
//  Descripcion clase:
//     -Mover datos de forma eficiente y segura entre capas de la aplicacion
//      en este caso solamente transfiere variables solo para actualizacion de usuario
//      como Nombre,Apellido,Alias,Correo,Password y ConfirmacionPassword
//=======================================================================================================================
    public class UsuarioRegistrodto{
    
    [Required(ErrorMessage="El nombre del usuario es obligatorio")]
    [MaxLength(50)]
    public string Nombre{get;set;} = "";
    [Required(ErrorMessage="El apellido del usuario es obligatorio")]
    [MaxLength(50)]
    public string Apellido{get;set;}= "";
    [Required(ErrorMessage="El alias del usuario es obligatorio")]
    [MaxLength(50)]
    public string Alias{get;set;}= "";
    [Required(ErrorMessage="El correo es obligatorio")]
    [EmailAddress(ErrorMessage="El formato del correo no es valido")]
    public string Correo{get;set;}= "";
    [Required(ErrorMessage="La contraseña es obligatoria")]
    [MinLength(6,ErrorMessage="La contraseña debe tener al menos 6 caracteres")]
    public string Password{get;set;}="";
    [Compare("Password",ErrorMessage="La confirmacion de la contraseña no coincide")]
    public string? ConfirmacionPassword {get;set;}

    }
}
