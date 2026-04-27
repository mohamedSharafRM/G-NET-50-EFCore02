using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore02Soln.EFCore02.Models;

public class Profile
{

    public int Id { get; set; }
    [MaxLength(100)]
    public string Bio { get; set; } = default!;
    [MaxLength(40)]
    public string Website { get; set; } = default!;
    [MaxLength(30)]
    public string Logo { get; set; } = default!;

    public int OrganizerId { get; set; }
    [ForeignKey(nameof(OrganizerId))]
    public Organizer Organizer { get; set; } = default!;
}
