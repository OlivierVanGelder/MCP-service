using MCPService.Models;

namespace MCPService.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllUsersAsync();
    }
}