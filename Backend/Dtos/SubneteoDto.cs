// ======================================================================================================================
//  Archivo:SubneteoDto.cs
//  Carpeta: Dtos
//  Namespace: Dtos.UsuarioActualizarDtos
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//  Descripcion archivo:
//   Modelo de crear subneteos y respuesta de subneteos utilizado para Entity Framework.
//   Este archivo utiliza:
// =======================================================================================================================

namespace Dtos.SubneteoDtos
{
//======================================================================================================================
//  Nombre clase: SubneteoCrearDto
//  Atributos publicos: Ip,CIDR,NumeroSubredes
//  Metodos:sin metodos
//  Descripcion clase:
//     -Mover datos de forma eficiente y segura entre capas de la aplicacion
//      en este caso solamente transfiere variables solo para crear el subneteo
//=======================================================================================================================
public class SubneteoCrearDto
    {
        public string Ip { get; set; }=""; 
        public string CIDR { get; set; }=""; 
        public int NumeroSubredes { get; set; }
    }
//======================================================================================================================
//  Nombre clase: SubneteoRespuestaDto
//  Atributos publicos: Id,Host,Broadcast,RangoNumericoIpUsables
//  Metodos:sin metodos
//  Descripcion clase:
//     -Mover datos de forma eficiente y segura entre capas de la aplicacion
//      en este caso solamente transfiere variables solo para  el resultado subneteo
//=======================================================================================================================
    public class SubneteoRespuestaDto
    {
        public int Id { get; set; }
        public string Host { get; set; } = "";
        public string Broadcast { get; set; } = "";
        public string RangoNumericoIpUsables { get; set; } = "";
    }
    
}