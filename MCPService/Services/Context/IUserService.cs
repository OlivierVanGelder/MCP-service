using MCPService.Models;

namespace MCPService.Services.Context
{
    public interface IUserService
    {
        Task<List<User>> GetAllUsersAsync();
    }
}