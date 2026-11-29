using NETCore.Encrypt.Extensions;

namespace EgitimPortali.Helpers
{
    public static class PasswordHelper
    {
        // Parolayı appsettings.json'daki tuz (salt) değeri ile MD5 olarak şifreler
        public static string Hash(string password, IConfiguration config)
        {
            var salt = config.GetValue<string>("AppSettings:MD5Salt");
            return (password + salt).MD5();
        }
    }
}
