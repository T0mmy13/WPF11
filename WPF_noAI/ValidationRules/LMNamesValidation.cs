using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WPF_noAI.ValidationRules
{
    internal class LMNameValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            bool findNoLetter = false;

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Ввод обязателен");
            }
            foreach(char symb in input)
            {
                if (!char.IsLetter(symb))
                {
                    findNoLetter = true;
                }
            }
            if (findNoLetter)
            {
                return new ValidationResult(false, "На ввод принимаются только буквы");
            }
            return ValidationResult.ValidResult;
        }
    }
}
