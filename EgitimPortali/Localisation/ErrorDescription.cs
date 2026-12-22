using Microsoft.AspNetCore.Identity;

namespace EgitimPortali.Localisation
{
    // Identity hata mesajlarının Türkçe karşılıkları
    public class ErrorDescription : IdentityErrorDescriber
    {
        public override IdentityError DefaultError()
            => new() { Code = nameof(DefaultError), Description = "Bilinmeyen bir hata oluştu!" };

        public override IdentityError DuplicateUserName(string userName)
            => new() { Code = nameof(DuplicateUserName), Description = $"{userName} kullanıcı adı kayıtlıdır!" };

        public override IdentityError DuplicateEmail(string email)
            => new() { Code = nameof(DuplicateEmail), Description = $"{email} e-posta adresi kayıtlıdır!" };

        public override IdentityError InvalidUserName(string userName)
            => new() { Code = nameof(InvalidUserName), Description = "Kullanıcı adı sadece İngilizce harf, rakam ve - . _ karakterlerinden oluşabilir!" };

        public override IdentityError InvalidEmail(string email)
            => new() { Code = nameof(InvalidEmail), Description = $"{email} geçerli bir e-posta adresi değildir!" };

        public override IdentityError PasswordMismatch()
            => new() { Code = nameof(PasswordMismatch), Description = "Parola hatalı!" };

        public override IdentityError PasswordTooShort(int length)
            => new() { Code = nameof(PasswordTooShort), Description = $"Parola en az {length} karakter olmalıdır!" };

        public override IdentityError PasswordRequiresDigit()
            => new() { Code = nameof(PasswordRequiresDigit), Description = "Parola en az bir rakam (0-9) içermelidir!" };

        public override IdentityError PasswordRequiresLower()
            => new() { Code = nameof(PasswordRequiresLower), Description = "Parola en az bir küçük harf (a-z) içermelidir!" };

        public override IdentityError PasswordRequiresUpper()
            => new() { Code = nameof(PasswordRequiresUpper), Description = "Parola en az bir büyük harf (A-Z) içermelidir!" };

        public override IdentityError PasswordRequiresNonAlphanumeric()
            => new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "Parola en az bir özel karakter (!, *, . gibi) içermelidir!" };

        public override IdentityError DuplicateRoleName(string role)
            => new() { Code = nameof(DuplicateRoleName), Description = $"{role} rolü zaten kayıtlıdır!" };

        public override IdentityError InvalidRoleName(string role)
            => new() { Code = nameof(InvalidRoleName), Description = $"{role} geçerli bir rol adı değildir!" };

        public override IdentityError UserAlreadyInRole(string role)
            => new() { Code = nameof(UserAlreadyInRole), Description = $"Kullanıcı zaten {role} rolünde!" };

        public override IdentityError UserNotInRole(string role)
            => new() { Code = nameof(UserNotInRole), Description = $"Kullanıcı {role} rolünde değil!" };

        public override IdentityError InvalidToken()
            => new() { Code = nameof(InvalidToken), Description = "Geçersiz işlem anahtarı!" };
    }
}
