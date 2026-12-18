using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;


namespace UP01.Shoes
{
    internal static class Core
    {
        internal const int ClientRole = 2;
        internal const int ManagerRole = 3;
        internal const int AdministratorRole = 4;

        internal static ShoesContext Open()
        {
            var context = new ShoesContext();
            context.Configuration.LazyLoadingEnabled = false;
            context.Configuration.ProxyCreationEnabled = false;
            return context;
        }

        internal static User Authenticate(string login, string password)
        {
            using (var context = Open())
            {
                var user = context.User.AsNoTracking().Include(item => item.Role)
                    .SingleOrDefault(item => item.Login == login);
                if (user == null || user.Password.Length != 96)
                {
                    return null;
                }

                // Первые 16 байт содержат индивидуальную соль, остальные 32 — хеш.
                var salt = new byte[16];
                for (int i = 0; i < salt.Length; i++)
                {
                    salt[i] = Convert.ToByte(user.Password.Substring(i * 2, 2), 16);
                }
                using (var key = new Rfc2898DeriveBytes(password, salt, 120000, HashAlgorithmName.SHA256))
                {
                    var hash = BitConverter.ToString(key.GetBytes(32)).Replace("-", "").ToLowerInvariant();
                    return user.RoleID >= ClientRole && user.RoleID <= AdministratorRole
                        && user.Password.Substring(32) == hash ? user : null;
                }
            }
        }
    }
}
