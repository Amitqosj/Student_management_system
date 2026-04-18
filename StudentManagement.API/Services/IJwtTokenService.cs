namespace StudentManagement.API.Services;

public interface IJwtTokenService
{
    /// <summary>Creates a signed JWT for the given subject (typically username).</summary>
    string CreateToken(string subject);
}
