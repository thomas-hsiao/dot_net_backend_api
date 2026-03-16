namespace back_end.Models;

public class UserRequest
{
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
}

public class UserResponse
{
    public long UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime? CreatedAt { get; set; }
}
