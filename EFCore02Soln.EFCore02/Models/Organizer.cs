namespace EFCore02Soln.EFCore02.Models;

public class Organizer
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? CompanyName { get; set; }
    public bool IsVerified { get; set; }
    public Profile Profile { get; set; } = default!;
}
