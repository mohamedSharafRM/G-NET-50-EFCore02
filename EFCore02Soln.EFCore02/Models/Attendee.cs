using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore02Soln.EFCore02.Models;

public class Attendee
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public Address Address { get; set; } = default!;
    public ICollection<Registration> Registrations { get; set; } = [];
    public Badge Badge { get; set; } = default!;
}
