using Microsoft.EntityFrameworkCore;

namespace RefreshToken.DTOS
{
    // used when i make table without primary key
    [Owned]
    public class RefreshTokenDTO
    {
        public string Token { get; set; }
        public DateTime ExpiresOn { get; set; }
        public bool IsExpired => DateTime.UtcNow >= ExpiresOn;
        public DateTime CreatedOn { get; set; }
        public DateTime? RevokedOn { get; set; }
        public bool IsActive => RevokedOn == null && !IsExpired;
    }
}
