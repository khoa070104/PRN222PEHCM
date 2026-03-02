using DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services
{
    public class AuthService : IAuthService
    {
        private readonly Fa25realEstateDbContext _dbContext;

        public AuthService(Fa25realEstateDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<(bool Success, int UserId, int UserRole)> LoginAsync(string username, string password)
        {
            var user = await _dbContext.SystemUsers.FirstOrDefaultAsync(
                    u => u.Username == username && u.UserPassword == password
                );

            if (user == null)
            {
                return (false, 0, 0);
            }
        
            return (true, user.UserId, user.UserRole); 
        }
    }
}
