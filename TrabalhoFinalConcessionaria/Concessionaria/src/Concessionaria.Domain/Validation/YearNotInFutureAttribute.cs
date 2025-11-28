using System;
using System.ComponentModel.DataAnnotations;

namespace Concessionaria.Domain.Validation
{
    public class YearNotInFutureAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is int year)
            {
                int currentYear = DateTime.Now.Year;
                return year <= currentYear;
            }

            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} não pode ser maior que o ano atual.";
        }
    }
}
