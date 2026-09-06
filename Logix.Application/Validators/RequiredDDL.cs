using Logix.Application.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.Validators
{
    /*public class RequiredDDLAttribute : ValidationAttribute
   {
       private readonly int _defaultValue;
       private readonly string msg;
       private ILocalizationService localization;

       public RequiredDDLAttribute(int defaultValue, string msg ="")
       {
           _defaultValue = defaultValue;
           this.msg = msg;
       }

       protected override ValidationResult IsValid(object value, ValidationContext validationContext)
       {
           var serviceProvider = validationContext.GetService(typeof(IServiceProvider)) as IServiceProvider;
            localization = serviceProvider.GetRequiredService<ILocalizationService>();

           if (value != null)
           {
               int intValue;
               if (int.TryParse(value.ToString(), out intValue))
               {
                   if (intValue == _defaultValue)
                   {
                       if (string.IsNullOrEmpty(msg))
                       {
                           return new ValidationResult(ErrorMessage ?? validationContext.DisplayName);
                       }

                       return new ValidationResult(ErrorMessage ?? validationContext.DisplayName + " - " + _localization.Get("Messages",msg));
                   }
               }
           }

           return ValidationResult.Success;
       }
   }*/

    /*  public class RequiredDDLAttribute : ValidationAttribute, IClientModelValidator
      {
          private readonly int _defaultValue;
          private readonly string msg;
          private ILocalizationService localization;

          public RequiredDDLAttribute(int defaultValue, string msg = "")
          {
              _defaultValue = defaultValue;
              this.msg = msg;
          }

          protected override ValidationResult IsValid(object value, ValidationContext validationContext)
          {
              var serviceProvider = validationContext.GetService(typeof(IServiceProvider)) as IServiceProvider;
              localization = serviceProvider.GetRequiredService<ILocalizationService>();

              if (value != null)
              {
                  int intValue;
                  if (int.TryParse(value.ToString(), out intValue))
                  {
                      if (intValue == _defaultValue)
                      {
                          if (string.IsNullOrEmpty(msg))
                          {
                              return new ValidationResult(ErrorMessage ?? validationContext.DisplayName);
                          }

                          return new ValidationResult(ErrorMessage ?? validationContext.DisplayName + " - " + _localization.Get("Messages",msg));
                      }
                  }
              }

              return ValidationResult.Success;
          }

          public void AddValidation(ClientModelValidationContext context)
          {
              MergeAttribute(context.Attributes, "data-val", "true");
              MergeAttribute(context.Attributes, "data-val-requiredddl", GetErrorMessage(context));

              var defaultValue = _defaultValue.ToString();
              MergeAttribute(context.Attributes, "data-default-value", defaultValue);
          }

          private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
          {
              if (attributes.ContainsKey(key))
              {
                  return false;
              }

              attributes.Add(key, value);
              return true;
          }

          private string GetErrorMessage(ClientModelValidationContext context)
          {
              if (string.IsNullOrEmpty(msg))
              {
                  return ErrorMessage ?? context.ModelMetadata.GetDisplayName();
              }

              return ErrorMessage ?? context.ModelMetadata.GetDisplayName() + " - " + _localization.Get("Messages",msg);
          }
      }*/
    public class RequiredDDLAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly int _defaultValue;
        private readonly string msg;
        private ILocalizationService localization;
        public RequiredDDLAttribute(int defaultValue, string msg = "")
        {
            _defaultValue = defaultValue;
            this.msg = msg;
        }
        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-requiredselect", GetErrorMessage(context));

            // Add additional attribute to check for selected value
            MergeAttribute(context.Attributes, "data-val-requiredselect-value", $"{_defaultValue}");
        }

       // public string GetErrorMessage() =>  $"Please select a valid option.";
        public string GetErrorMessage(ClientModelValidationContext context)
        {
            if (string.IsNullOrEmpty(msg))
            {
                return ErrorMessage ?? context.ModelMetadata.GetDisplayName();
            }

            return ErrorMessage ?? context.ModelMetadata.GetDisplayName() + " - " + localization.Get("Messages",msg);
           // return ErrorMessage ?? context.ModelMetadata.GetDisplayName() + " - " + _localization.Get("Messages",msg);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var serviceProvider = validationContext.GetService(typeof(IServiceProvider)) as IServiceProvider;
            localization = serviceProvider.GetRequiredService<ILocalizationService>();

            if (value != null)
            {
                int intValue;
                if (int.TryParse(value.ToString(), out intValue))
                {
                    if (intValue == _defaultValue)
                    {
                        if (string.IsNullOrEmpty(msg))
                        {
                            return new ValidationResult(ErrorMessage ?? validationContext.DisplayName);
                        }

                        return new ValidationResult(ErrorMessage ?? validationContext.DisplayName + " - " + localization.Get("Messages",msg));
                    }
                }
            }

            return ValidationResult.Success;
        }

        private static bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
            {
                return false;
            }

            attributes.Add(key, value);
            return true;
        }
    }
}
