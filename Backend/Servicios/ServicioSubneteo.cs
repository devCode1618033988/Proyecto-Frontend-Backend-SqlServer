// ======================================================================================================================
//  Archivo: ServicioJwt.cs
//  Carpeta: Servicios
//  Namespace: Servicios.ServicioJWT
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//   Este archivo utiliza:
//     - System.Net: Importa tipos para trabajar con direcciones IP (IPAddress).
// =======================================================================================================================


namespace Servicios.Subneteo
{using System.Net;
//======================================================================================================================
//  Nombre clase: ServicioSubneteo
//  Atributo privado: 
//  Constructor:
//  - ServicioJwt(IConfiguration configuracion):recibe la configuracion por inyeccion de dependencias
//  ASP.NEt crea una instancia de esta clase y pasa la configuracion automaticamente
//  Metodos:
//  -GenerarTokenJWT(Usuario usuario):recibe un objeto usuario con la informacion del usuario autenticado
//   para generar un token  y retornar el token
//  - 
//  Descripcion:
//    -Es  ServicioJwt sirve para generar token de autenticacion.
//=======================================================================================================================
    public class ServicioSubneteo
    {
//Metodo publico que recibe una Ip y un Cidr y devuelve una tupla con: Host (la IP original) Broadcast y Rango de hosts.
        public (string Host, string Broadcast, string Rango) Calcular(string ipStr, int cidr)
        {
//=============Intenta parsear la cadena ipStr a un objeto IPAddress si falla lanza ArgumentException====================
            if (!IPAddress.TryParse(ipStr, out var ip))
                throw new ArgumentException("IP inválida.");

//==============Convertimos la IP (IPAddress) a su representacion numerica===============================================

            uint ipNum = IpToUint(ip);
//==============Calcula la mascara de red en formato uint a partir del prefijo CIDR=======================================
//==============Si cidr == 0 -> mascara 0.0.0.0 (valor 0)=================================================================
//==============En caso contrario se desplaza uint.MaxValue (todos 1s) a la izquierda (32 - cidr) bits====================
//==============Ejemplo: cidr=24 -> mask = 0xFFFFFFFF << 8 -> 0xFFFFFF00 (255.255.255.0)==================================
            uint mask = cidr == 0 ? 0 : uint.MaxValue << (32 - cidr);

//==============Calcula la direccion de red aplicando AND entre la IP y la mascara========================================
            uint network = ipNum & mask;
//==============Calcula la direccion broadcast: pone a 1 todos los bits de host (network OR NOT(mask))====================
            uint broadcast = network | ~mask;

//===============Calcula el primer host valido: network + 1===============================================================
            string firstHost = UintToIp(network + 1);

//===============Calcula el ultimo host valido: broadcast - 1=============================================================
            string lastHost  = UintToIp(broadcast - 1);

//================Forma una representacion legible del rango de hosts=====================================================
            string hostRange = $"{firstHost} - {lastHost}";

//================Devuelve la tupla: Host original (como string) Broadcast y Rango de hosts===============================
            return (UintToIp(ipNum), UintToIp(broadcast), hostRange);
        }
//================Metodo auxiliar privado que convierte una IP (IPAddress) a uint=========================================
        private uint IpToUint(IPAddress ip)
        {
//=================Obtiene los bytes de la IP en el orden que devuelve GetAddressBytes====================================
            byte[] bytes = ip.GetAddressBytes();
//=================Se invierte el array de bytes porque BitConverter.ToUInt32 interpreta los bytes
            Array.Reverse(bytes);
//==================Convierte los 4 bytes ya invertidos a un uint==========================================================
            return BitConverter.ToUInt32(bytes, 0);
        }

        private string UintToIp(uint value)
        {
// Convierte el número entero (uint) en un arreglo de 4 bytes.
            byte[] bytes = BitConverter.GetBytes(value);
// Invertimos el arreglo para obtener el orden correcto (big-endian) que es el formato estandar de direcciones IPv4 (network byte order).
            Array.Reverse(bytes);
// Creamos un objeto IPAddress usando esos 4 bytes.Luego ToString() convierte la IP a su formato con puntos (ej.: "192.168.1.1").
            return new IPAddress(bytes).ToString();
        }
    }
}