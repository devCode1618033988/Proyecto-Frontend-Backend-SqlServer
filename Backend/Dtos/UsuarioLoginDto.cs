// ======================================================================================================================
//  Archivo: UsuarioLoginDto.cs
//  Carpeta: Dtos
//  Namespace: Dtos.UsuarioLoginDtos
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//  Descripcion archivo:
//   Modelo de usuario utilizado para Entity Framework.
//   Este archivo utiliza:
//     - System.ComponentModel.DataAnnotations: Para validaciones automáticas (como [Required], [StringLength]) atributos.
// =======================================================================================================================




namespace Dtos.UsuarioLogindtos
{
    using System.ComponentModel.DataAnnotations;
//======================================================================================================================
//  Nombre clase: UsuarioLoginDto
//  Atributos publicos: Correo,PasswordHash
//  Metodos:
//  Descripcion clase:
//     -Mover datos de forma eficiente y segura entre capas de la aplicacion.
//      en este caso solamente transfiere correo y password
//=======================================================================================================================
    public class UsuarioLoginDto
    {
        [Required(ErrorMessage ="El correo es requerido")]
        [EmailAddress(ErrorMessage ="El formato del correo no esvalido")]
        public string Correo {get;set;}=null!;

        [Required(ErrorMessage ="La contraseña es requerid")]
        public string PasswordHash {get;set;}=null!;

        
    }
}