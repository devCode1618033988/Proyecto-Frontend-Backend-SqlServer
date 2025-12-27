// ======================================================================================================================
//  Archivo: AppContextoDb.cs
//  Carpeta: Servicios
//  Namespace: App.Contexto
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//   Este archivo utiliza:
//    - Microsoft.EntityFrameworkCore: Entity Framework Core (EF Core)
//      es un mapeador de bases de datos de objetos moderno que permite 
//      crear una capa de acceso a datos limpia.
//    - Modelos.Usuario: Importa el modelo Usuario con la informacion.
//    - Modelos.Conversion:importa el modelo Conversion con la estructura de variables
//    - Modelos.Subneteo:importa el modelo Subneteo con la estructura de variables
// =======================================================================================================================

using Microsoft.EntityFrameworkCore;
using Modelos.Usuario;
using Modelos.Conversion;
using Modelos.Subneteo;

namespace App.Contexto
{
//============================================================f2eda7b679c94a198d211f0c5276b8ca==========================
//  Nombre clase: ContextoAppDb
//  Herencia: DbContext
//  Atributos publicos: DbSet<Usuario>Usuarios
//  Constructor:
//  - ContextoAppDb(DbContextOptions<ContextoAppDB> options):recibe la herencia de la clase DbContext 
//  Descripcion clase:
//    -Dbcontext en ASP.NET es el que crea la relacion entre el modelo y la base de datos.
//=======================================================================================================================
public class ContextoAppDB : DbContext
    {
//=======================Atributos de la Clase ContextoAppDb===f2eda7b679c94a198d211f0c5276b8ca==========================
//=======================================================================================================================
    public DbSet<Usuario> Usuarios{get;set;} = null!;
    public DbSet<Conversion> Conversiones { get; set; } = null!;

     public DbSet<Subneteo> Subneteos { get; set; } = null!;
//=======================Constructor Clase ContextoAppDb========f2eda7b679c94a198d211f0c5276b8ca==========================
//========================================================================================================================
    public ContextoAppDB(DbContextOptions<ContextoAppDB> options) : base(options){}
    }
}