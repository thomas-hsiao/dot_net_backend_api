namespace back_end.Entities;

public class Users
{
    public long UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime? CreatedAt { get; set; }
}
