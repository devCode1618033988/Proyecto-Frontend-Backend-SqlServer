// ======================================================================================================================
//  Archivo: PasswordHasher.cs
//  Carpeta: Servicios
//  Namespace: s/n
//  Autor: Gustavo Gutierrez Sanchez
//  Alias-Programador:devdrx1618033988
//   Este archivo utiliza:
//     -Bcrypt.Net-Next  permite hashear y verificar contraseñas de forma segura
// =======================================================================================================================

//======================================================================================================================
//  Nombre clase: PasswordHasher
//  Atributos publicos: 
//  Metodos:
//  PasswordHash(string password):recibe un string password y retorna un string con hash incluye salt
//  VerificacionPassword():recibe dos string password y el PasswordHash retorna true si
//  las contraseñas son iguales o false si son diferentes
//  Descripcion:
//    -Clase que sirve para hashear un password y verificar si el hash coincide.
//=======================================================================================================================
public class PasswordHasher
{
//=======================Constructor de la  Clase PasswordHasher=============f2eda7b679c94a198d211f0c5276b8ca==============
//=========================================================================================================================
        public PasswordHasher(){}
//=======================Metodo PasswordHash=================================f2eda7b679c94a198d211f0c5276b8ca=还不错。======
//=========================================================================================================================
public static string PasswordHash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
//=====================Metodo VerificacionPassword===========================f2eda7b679c94a198d211f0c5276b8ca==============
//=========================================================================================================================

public static bool VerificacionPassword(string password,string PasswordHash)
    {
        return BCrypt.Net.BCrypt.Verify(password,PasswordHash);
    }
}