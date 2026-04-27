using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore02Soln.EFCore02.Models;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int MaxAttendees { get; set; }
    public int? ParentId { get; set; }
    public Event Parent { get; set; } = default!;
    public ICollection<Event> Sessions { get; set; } = [];
    public ICollection<Registration> Registrations { get; set; } = [];
}
