using System.ComponentModel.DataAnnotations;

namespace UserCQRSTemplate.Features.Users.Common.Optioins
{
    public class JwtOptions
    {
        public const string SectionName = "JwtSettings";
        [Required]
        [MinLength(32, ErrorMessage = "SecretKey must be at least 32 characters long.")]
        public string SecretKey { get; set; } = string.Empty;
        [Required]
        public string Issuer { get; set; } = string.Empty;
        [Required]
        public string Audience { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]
        public int ExpirationMinutes { get; set; }
    }
}
