using MockDigiLockerAPI.DTOs;
using MockDigiLockerAPI.Models;

namespace MockDigiLockerAPI.Interfaces
{
    public interface IAuthService
    {
        string GenerateToken(ApiClient apiClient);
        Task<ApiClient> ValidateClient(LoginRequestDTO requestDTO);
    }
}