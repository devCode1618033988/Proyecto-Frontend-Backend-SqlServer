// ======================================================================================================================
//  Archivo: Usuario.cs
//  Carpeta: Modelos
//  Namespace: Modelos.Usuario
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//  Descripcion:
//   Modelo de usuario utilizado para Entity Framework.
//   Este archivo utiliza:
//     - System.ComponentModel.DataAnnotations: Para validaciones automáticas (como [Required], [StringLength]) atributos.
// =======================================================================================================================

namespace Modelos.Usuario
{
    using System.ComponentModel.DataAnnotations;
//======================================================================================================================
//  Nombre clase: Usuario
//  Atributos publicos: Id,Nombre,Apellido,Alias,Correo,PasswordHash
//  Metodos:
//  -void SetPassword(string password):recibe un string password y lo hashea a traves del servicio
//  PasswordHasher con su metedo PasswordHash(string)
//  -bool VerificacionPassword(string password):recibe un password y lo verifica atraves del servicio
//  PasswordHasher con su metodo VerificacionPassword(password,PasswordHash) 
//  Descripcion:
//  -Modelo de usuario utilizado para Entity Framework.
//=======================================================================================================================
    public class Usuario{

//=======================Atributos de la Clase Usuario===========f2eda7b679c94a198d211f0c5276b8ca==========================
//=========================================================================================================================
        [Key]
        public int Id {get;set;}
        [Required(ErrorMessage="El nombre de usuario es obligatorio")]
        [MaxLength(50)]
        public string Nombre {get;set;}= null!;

        [Required(ErrorMessage="El apellido de usuario es obligatorio")]
        [MaxLength(50)]
        public string Apellido {get;set;}= null!;

        [Required(ErrorMessage="El alias de usuario es obligatorio")]
        [MaxLength(50)]
        public string Alias {get;set;}= null!;

        [Required(ErrorMessage="El correo de usuario es obligatorio")]
        [EmailAddress(ErrorMessage ="El formato del correo no es valido")]
        public string Correo {get;set;}= null!;
        [Required(ErrorMessage ="La contraseña es obligatoria")]
        public string PasswordHash{get;set;}= null!;
//=======================Constructor de la  Clase Usuario========f2eda7b679c94a198d211f0c5276b8ca==========================
//=========================================================================================================================
        public Usuario(){}
//=======================Metodos de la Clase Usuario=============f2eda7b679c94a198d211f0c5276b8ca==========================
//=========================================================================================================================

public void SetPassword(string password)
        {
            PasswordHash=PasswordHasher.PasswordHash(password);
        }
public bool VerificacionPassword(string password)
        {
            return PasswordHasher.VerificacionPassword(password,PasswordHash);
        }


    }
}



