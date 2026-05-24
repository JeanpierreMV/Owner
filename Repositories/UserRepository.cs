using Uproyecto.Models;
using Uproyecto.Data;
using Microsoft.EntityFrameworkCore;

namespace Uproyecto.Repositories
{
    public class UserRepository:IUserRepository
    {
        private readonly AppDbContext _Context;
            
        public UserRepository(AppDbContext context)
        {
            _Context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _Context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> CreateAsync(User user)
        {
            _Context.Users.Add(user);
            await _Context.SaveChangesAsync();
            return user;
        }

    }
}
