using EFCore02Soln.EFCore02.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore02Soln.EFCore02.Models;

public class Badge
{
    public Guid Id {  get; set; }
    public DateTime IssueDate { get; set; }
    public Tier Tier { get; set; }
    public int AttendeeId { get; set; }
    //[ForeignKey(nameof(AttendeeId))]
    public Attendee Attendee { get; set; } = default!;
}


