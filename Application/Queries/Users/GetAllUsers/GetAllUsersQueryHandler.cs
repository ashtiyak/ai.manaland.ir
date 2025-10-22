using MediatR;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces;
using Application.DTOs.User;

namespace Application.Queries.Users.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserListDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllUsersQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<UserListDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users.AsQueryable();

        // Apply filters
        //if (request.IsActive.HasValue)
        //{
        //    query = query.Where(u => u.IsActive == request.IsActive.Value);
        //}

        if (request.Role.HasValue)
        {
            query = query.Where(u => u.Role == request.Role.Value);
        }

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(u => 
                u.FirstName.ToLower().Contains(searchTerm) ||
                u.LastName.ToLower().Contains(searchTerm) ||
                u.Email.ToLower().Contains(searchTerm) ||
                 u.IdCode.ToLower().Contains(searchTerm) ||
                u.Phone.Contains(searchTerm));
        }

        var users = await query
            .OrderByDescending(u => u.CreatedDate)
            .ThenBy(u => u.FirstName)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<UserListDto>>(users);
    }
}