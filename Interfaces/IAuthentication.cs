using renjibackend.Models;
using renjibackend.DTO;


namespace renjibackend.Interfaces
{   
    // For Database Communication
    public interface IAuthenticationRepo
    {
        Task<bool> EmailExistAsync(string email, CancellationToken cancellationToken);
        Task AddUserAsync(User user, CancellationToken cancellationToken);     
        Task<User> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
        Task<List<Departments>> GetDepartmentAsync(CancellationToken cancellationToken);
    }

    // For User Authentcation Methods
    public interface IUserAuthentication
    {
        Task<Response> RegisterUser(RegisterRequest request, CancellationToken cancellationToken);
        Task<Response> GetDepartment(CancellationToken cancellationToken);
        Task<Response> LoginUser(LoginRequest request, bool rememberMe, CancellationToken cancellationToken);
    }
}

