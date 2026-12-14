
using System;
using System.Security.Cryptography;

namespace Banco.CapaLogica
{
    public class Seguridad
    {
        public static string CrearHash(string password)
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            //Aqui esta el metodo de seguridad implementado en passwords
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 100000))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return "PBKDF2$100000$" +
                    Convert.ToBase64String(salt) + "$" +
                    Convert.ToBase64String(hash);
            }
        }

        public static bool VerificarPassword(
            string password, string hashGuardado)
        {
            try
            {
                string[] partes = hashGuardado.Split('$');

                if (partes.Length != 4 ||
                    partes[0] != "PBKDF2")
                    return false;

                int iteraciones = Convert.ToInt32(partes[1]);

                byte[] salt =
                    Convert.FromBase64String(partes[2]);

                byte[] hashOriginal =
                    Convert.FromBase64String(partes[3]);

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password, salt, iteraciones))
                {
                    byte[] hashNuevo = pbkdf2.GetBytes(32);

                    return Comparar(hashOriginal, hashNuevo);
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool Comparar(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
                return false;

            int resultado = 0;

            for (int i = 0; i < a.Length; i++)
            {
                resultado |= a[i] ^ b[i];
            }

            return resultado == 0;
        }
    }
}
