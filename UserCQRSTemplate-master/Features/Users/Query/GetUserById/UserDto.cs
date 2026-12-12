namespace UserCQRSTemplate.Features.Users.Query.GetUserById
{
    public record UserDto(
        Guid Id,
        string FirstName,
        string Email,
        string Role,
        DateTime CreatedAt
    );
}
