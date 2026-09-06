
using System.ComponentModel.DataAnnotations;

namespace Logix.Application.Validators
{
    public class NonZeroIfEnabledAttribute : ValidationAttribute
    {
        public override bool RequiresValidationContext => true;

        //protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        //{
        //    var instance = validationContext.ObjectInstance as OPMPayrollDto;
        //    int intValue;
        //    if (value != null)
        //    { 
        //    if(int.TryParse(value.ToString(), out intValue))
        //    if (instance is not null && instance.EnableBranch && intValue == 0)
        //    {
        //        return new ValidationResult(ErrorMessage);
        //    }
        //    }

        //    return ValidationResult.Success;
        //}
    }
}
