namespace Jilo_Auth.Domain.Model;

public class User
{
    public Guid Id { get; set; }
    
    public string? Name { get; set; }
    
    public string? Email { get; set; }
    
    public string HashedPassword { get; set; }

    public string PhoneNumber { get; set; }

    public int? GreenFlag { get; set; }
    
    public int? RedFlag { get; set; }

    public string? Online { get; set; } // Онлайн, Офлайн, Не Беспокоить
    
}