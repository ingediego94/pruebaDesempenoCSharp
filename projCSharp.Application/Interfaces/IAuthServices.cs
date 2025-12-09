using projCSharp.Application.DTOs;

namespace projCSharp.Application.Interfaces;

public interface IAuthServices
{
    Task<UserAuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<UserRegisterResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<UserAuthResponseDto> RefreshAsync(RefreshDto refreshDto);
    Task<bool> RevokeAsync(RevokeTokenDto revokeTokenDto);
}