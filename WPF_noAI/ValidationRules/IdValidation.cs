using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WPF_noAI.ValidationRules
{
    internal class IdValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Ввод id обязателен");
            }
            if(!int.TryParse(input, out int p))
            {
                return new ValidationResult(false, "id может быть только целым числом");
            }
            if(Convert.ToInt32(input) < 0)
            {
                return new ValidationResult(false, "id может быть только положительным числом");
            }
            return ValidationResult.ValidResult;
        }
    }
}
