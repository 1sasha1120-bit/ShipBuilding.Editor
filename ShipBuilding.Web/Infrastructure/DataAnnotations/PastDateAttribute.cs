using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using static ShipBuilding.Web.Resources.WebMessages;

namespace ShipBuilding.Web.Infrastructure.DataAnnotations
{
    public class PastDateAttribute : ValidationAttribute, IClientModelValidator
    {
        public PastDateAttribute() : base(FutureDateMessage)
        {
        }

        protected override ValidationResult? IsValid(object? value,
            ValidationContext validationContext)
        {
            if (value is DateTime date && date > DateTime.Now)
            {
                return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }
            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            // Додаємо атрибут, який JS зможе прочитати
            context.Attributes.Add("data-val", "true");
            context.Attributes.Add("data-val-pastdate",
                FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        }
    }
}
