using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services
{
    public interface IAuthService
    {
        // Tuple
        Task<(bool Success, int UserId, int UserRole)> LoginAsync(string username, string password);
        
    }
}
