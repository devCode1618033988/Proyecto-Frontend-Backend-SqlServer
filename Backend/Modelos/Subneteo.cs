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
//     -Modelos.Usuario:Importa el modelo del usuario.
// =======================================================================================================================
namespace Modelos.Subneteo
{
    using System.ComponentModel.DataAnnotations;
    using Modelos.Usuario;
//======================================================================================================================
//  Nombre clase: Subneteo
//  Atributos publicos: Id,UsuarioId,Ip,CIDR,NumeroSubredes,Host,Broadcast,RangoNumericoIpUsables objeto Usuario
//  Metodos:
//  Descripcion:
//  -Modelo de subneteo utilizado para Entity Framework.
//=======================================================================================================================
    public class Subneteo
    {
//=======================Atributos de la Clase Usuario===========f2eda7b679c94a198d211f0c5276b8ca==========================
//=========================================================================================================================
        [Key]
     
        public int Id {get;set;}
        //Identificador fk de usurio id
        public int UsuarioId { get; set; }
       
       public string? Ip{get;set;}

       public string? CIDR {get;set;}

       public int NumeroSubredes {get;set;}

       public string Host {get;set;}="";

       public string Broadcast {get;set;}="";

       public string RangoNumericoIpUsables {get;set;}= "";
       //Objeto usuario
        public Usuario? Usuario { get; set; }

    }


}