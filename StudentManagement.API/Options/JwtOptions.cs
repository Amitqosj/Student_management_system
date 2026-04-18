namespace StudentManagement.API.Options;

/// <summary>
/// Bound from the "Jwt" configuration section.
/// </summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>
    /// Symmetric key for signing and validating tokens (use a long random value in production).
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// Access token lifetime in minutes.
    /// </summary>
    public int ExpiryMinutes { get; set; } = 60;
}
