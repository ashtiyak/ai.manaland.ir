using MediatR;
using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces;
using Application.Common.Exceptions;
using Application.DTOs.User;
using AutoMapper;
using Domain.Entities.Users;

namespace Application.Commands.Users.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateUserCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException(nameof(User), request.Id);
        }

        // Check if email is being changed and if new email already exists
        if (user.Email != request.Email)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.Id != request.Id, cancellationToken);

            if (existingUser != null)
            {
                throw new InvalidOperationException("User with this email already exists");
            }
           
        }

        // Check if phone is being changed and if new phone already exists
        if (user.Phone != request.Phone)
        {
            var existingUserByPhone = await _context.Users
                .FirstOrDefaultAsync(u => u.Phone == request.Phone && u.Id != request.Id, cancellationToken);

            if (existingUserByPhone != null)
            {
                throw new InvalidOperationException("User with this phone number already exists");
            }
        }

        // Update user properties
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Email = request.Email;
        user.Phone = request.Phone;
        user.SectionOrganization = request.SectionOrganization;
        user.Role = request.Role;
        user.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserDto>(user);
    }
}