using HotelBookingSystem.Models;
using HotelBookingSystem.Repositories;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Data;
using HotelBookingSystem.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;
    private readonly AppDbContext    _context;

    public UserService(IUserRepository repo, AppDbContext context)
    {
        _repo    = repo;
        _context = context;
    }

    public async Task<UserDto> RegisterUserAsync(UserCreateDto dto)
    {
        var existing = await _repo.GetByEmailAsync(dto.Email);

        if (existing != null)
            throw new ConflictException($"An account with email '{dto.Email}' already exists.");

        var user = new User
        {
            Name     = dto.Name,
            Email    = dto.Email,
            PhoneNo  = dto.PhoneNo,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role     = dto.Role
        };

        await _repo.AddAsync(user);
        await _context.SaveChangesAsync();

        return Map(user);
    }

    public async Task<User?> GetEntityByEmailAsync(string email)
        => await _repo.GetByEmailAsync(email);

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        return user == null ? null : Map(user);
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _repo.GetAllAsync();
        return users.Select(Map);
    }

    public async Task<bool> UpdateUserAsync(UserDto dto)
    {
        var user = await _repo.GetByIdAsync(dto.Id);

        if (user == null)
            throw new NotFoundException($"User {dto.Id} not found.");

        var emailTaken = await _repo.GetByEmailAsync(dto.Email);

        if (emailTaken != null && emailTaken.Id != dto.Id)
            throw new ConflictException($"Email '{dto.Email}' is already in use.");

        user.Name    = dto.Name;
        user.Email   = dto.Email;
        user.PhoneNo = dto.PhoneNo;
        user.Role    = dto.Role;

        _repo.Update(user);

        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyException("User was modified by another process. Please retry.");
        }
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            throw new NotFoundException($"User {id} not found.");

        _repo.Delete(user);
        await _context.SaveChangesAsync();

        return true;
    }

    private static UserDto Map(User u) => new()
    {
        Id      = u.Id,
        Name    = u.Name,
        Email   = u.Email,
        PhoneNo = u.PhoneNo,
        Role    = u.Role
    };
}