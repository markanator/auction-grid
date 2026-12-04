using System.ComponentModel.DataAnnotations;

namespace AuctionService;

// Expects a UTC value. A missing value is left to [Required].
public class InTheFutureAttribute : ValidationAttribute
{
    public InTheFutureAttribute() : base("The {0} field must be in the future.") { }

    public override bool IsValid(object value) => value is not DateTime time || time > DateTime.UtcNow;
}
