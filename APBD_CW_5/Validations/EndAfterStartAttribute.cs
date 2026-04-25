using System.ComponentModel.DataAnnotations;

namespace APBD_CW_5.Validations;

public class EndAfterStartAttribute : ValidationAttribute
{
    private readonly string _startTimeProp;

    public EndAfterStartAttribute(string startTimeProp)
    {
        _startTimeProp = startTimeProp;
        ErrorMessage = "End time must be after start time";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var endTime = value as TimeSpan?;
        var startTimeProp = validationContext.ObjectType.GetProperty(_startTimeProp);

        if (startTimeProp == null)
        {
            return new ValidationResult($"Property {_startTimeProp} does not exist");
        }

        var startTime = startTimeProp.GetValue(validationContext.ObjectInstance) as TimeSpan?;

        if (startTime.HasValue && endTime.HasValue && endTime.Value <= startTime.Value)
        {
            return new ValidationResult(ErrorMessage);
        }

        return ValidationResult.Success;
    }
}