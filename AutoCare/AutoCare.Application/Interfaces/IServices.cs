namespace AutoCare.Application;
public interface ICrudService<TDto> where TDto : Dto
{
    Task<List<TDto>> GetAllAsync();
    Task<TDto?> SaveAsync(int id, TDto dto);
    Task<bool> DeleteAsync(int id);
}
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
public class BusinessException(string message) : Exception(message);
