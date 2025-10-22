using Domain.Common;
using Domain.Enum;

namespace Domain.Entities.Users;

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string IdCode { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? SectionOrganization { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public DateTime? LastLoginDate { get; set; }
    public string? ResetPasswordToken { get; set; }
    public DateTime? ResetPasswordTokenExpiry { get; set; }

}