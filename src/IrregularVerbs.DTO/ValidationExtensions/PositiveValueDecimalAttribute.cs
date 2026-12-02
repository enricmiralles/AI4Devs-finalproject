using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;

namespace IrregularVerbs.DTO.ValidationExtensions
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class PositiveValueDecimalAttribute : ValidationAttribute
    {


        public PositiveValueDecimalAttribute()
        {
        }


        private object _typeId = new object();
        public override object TypeId
        {
            get
            {
                return this._typeId;
            }
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (validationContext == null)
            {
                throw new ArgumentNullException("validationContext");
            }

            try
            {
                if (value != null)
                {
                    double valor = double.Parse(value.ToString());

                    if (valor < 0.0)
                    {
                        //
                        return new ValidationResult(this.FormatErrorMessage(validationContext.DisplayName), new[] { validationContext.MemberName });
                    }
                    else
                    {
                        return ValidationResult.Success;
                    }
                }
                else
                {
                    return ValidationResult.Success;
                }
            }
            catch (Exception ex)
            {
                return new ValidationResult(ex.Message);
            }

        }

        public override string FormatErrorMessage(string name)
        {
            return string.Format(
                CultureInfo.CurrentCulture,
                base.ErrorMessageString,
                name
                );
        }

    }
}
