// ======================================================================================================================
//  Archivo: Convertir.cs
//  Carpeta: Servicios
//  Namespace: Servicios.Convertir
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//  Este archivo utiliza:
//   
// =======================================================================================================================

namespace Servicios.Convertir
{
    public class Convertir
    {
//======================================================================================================================
//  Nombre clase: Convertir
//  Atributos publicos: 
//  Metodos:
//  Convertir():No recibe parametros
//  Descripcion:
//    -Clase que sirve para convertir unidades de almacenamiento a traves de su metodo Convertir.
//=======================================================================================================================
        
 //=========================Diccionario privado que almacena el valor de cada unidad=====================================
        private readonly Dictionary<string, double> factores;


//===========================Constructor de la clase convertir que inicializa un dicionario===============================
        public Convertir()
        {
// Diccionario con su valor el StringComparer.OrdinalIgnoreCase permite que las claves no distingan entre mayusculas y minusculas.
           
            factores = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                { "bit", 1.0 / 8 },
                { "byte", 1 },
                { "kb", 1024 },
                { "mb", 1024 * 1024 },
                { "gb", 1024 * 1024 * 1024 },
                { "tb", 1024d * 1024 * 1024 * 1024 }
            };
        }
//========================Método publico que convierte una cantidad entre dos unidades=========================================
        public double ConvertirUnidades(double cantidad, string unidadOriginal, string unidadConvertir)
        {
//=========================Validacion: no se permiten unidades nulas o vacias===================================================
            if (string.IsNullOrWhiteSpace(unidadOriginal) || string.IsNullOrWhiteSpace(unidadConvertir))
                throw new ArgumentException("Las unidades no pueden estar vacías.");
//========================Se normalizan las unidades: elimina espacios y convierte a minusculas=================================
            unidadOriginal = unidadOriginal.Trim().ToLower();
            unidadConvertir = unidadConvertir.Trim().ToLower();
//========================Valida que la unidad original exista en el diccionario================================================
            if (!factores.ContainsKey(unidadOriginal))
                throw new ArgumentException($"Unidad original no válida: {unidadOriginal}");
//=========================Verifica que la unidad destino exista en el diccionario===============================================
            if (!factores.ContainsKey(unidadConvertir))
                throw new ArgumentException($"Unidad a convertir no válida: {unidadConvertir}");

//=========================Convierte la cantidad original a bytes usando su factor correspondiente================================
            double bytes = cantidad * factores[unidadOriginal];

//=========================Convierte los bytes a la unidad deseada dividiendo entre su factor correspondiente===================== 
            return bytes / factores[unidadConvertir];
        }
    }
}