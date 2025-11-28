using System;
using System.ComponentModel.DataAnnotations;

namespace Concessionaria.Domain.Validation
{
    public class PositivePriceAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is decimal price)
            {
                return price > 0;
            }

            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} deve ser maior que zero.";
        }
    }
}
