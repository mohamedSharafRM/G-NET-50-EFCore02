namespace EFCore02Soln.EFCore02.Models;

public class Registration
{
    // surrogate key
    public int Id { get; set; }
    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = default!;
    public int EventId { get; set; }
    public Event Event { get; set; } = default!;
    public DateTime RegisteredAt { get; set; }
    public string? Note { get; set; }
}
