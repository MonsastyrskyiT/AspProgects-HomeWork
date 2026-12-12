using Microsoft.AspNetCore.Identity;

namespace UserCQRSTemplate.Entity
{
    public class User : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt {  get; set; }
    }
}
