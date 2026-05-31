using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartGym.Application.Interfaces;
using SmartGym.Application.Models.User;
using SmartGym.Infrastructure.Data;

namespace SmartGym.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly SmartGymDbContext _context;
        public UserService(SmartGymDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
             .Select(u => new UserDto
             {
                 Id = u.Id,
                 FullName = u.FullName,
                 Role = u.Role
             })
             .ToListAsync();

            return users;
        }
    }
}
