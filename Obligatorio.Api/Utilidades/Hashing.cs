using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilidades
{
    public class Hashing
    {
        public static string HashPassword(string password, int workFactor)
        {
            // Generar el hash de la contraseña usando BCrypt
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            // Verificar si la contraseña coincide con el hash
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}


