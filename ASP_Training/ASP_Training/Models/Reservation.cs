using System.ComponentModel.DataAnnotations;

namespace ASP_Training.Models;

public class Reservation : IValidatableObject
{
    
    public int Id { get; set; }
    
    public int RoomId { get; set; }
    
    [Required]
    public string OrganizerName { get; set; } = String.Empty;
    
    public string Topic { get; set; } =  String.Empty;
    
    public DateOnly Date { get; set; }

    public TimeOnly StartTime {get; set; }
    
    public TimeOnly EndTIme {get; set; }

    public string Status {get; set; } = String.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {

        if (EndTIme < StartTime)
        {
            yield return new ValidationResult("EndTIme must be after StartTime and EndTime" ,
                new[] { nameof(StartTime), nameof(EndTIme) });
        }
    } 
}