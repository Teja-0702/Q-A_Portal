namespace shared;

public class AuthDto
{
    public string AccessToken { get; set; } = string.Empty;
    public UserDto User { get; set; } = new UserDto();
}
