using MockDigiLockerAPI.DTOs;

public interface IDigiLockerService
{
    Task<DocumentResponseDto> GetDocumentAsync();
}



