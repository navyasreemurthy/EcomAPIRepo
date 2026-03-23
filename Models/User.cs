namespace EcommerceAPI.Models
{
  public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string? Mobile { get; set; }
    public string PasswordHash { get; set; } = null!;
     public DateTime CreatedAt { get; set; }
     public DateTime UpdatedAt { get; set; }
     public bool ISActive { get; set; }
    }
}