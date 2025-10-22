using MediatR;
using Application.DTOs.User;
using Domain.Enum;

namespace Application.Queries.Users.GetAllUsers;

public class GetAllUsersQuery : IRequest<List<UserListDto>>
{
    public UserRole? Role { get; set; }
    public bool? IsEmailVerified { get; set; }
    public string? Company { get; set; }
    public bool? IsActive { get; set; } = true;
    public string? SearchTerm { get; set; }
}