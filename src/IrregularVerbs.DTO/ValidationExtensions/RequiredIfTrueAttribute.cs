using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace IrregularVerbs.DTO.ValidationExtensions
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class RequiredIfTrueAttribute : ValidationAttribute
    {
        public PropertyNameValues TargetProp { get; set; }

        public RequiredIfTrueAttribute(string compPropName, string[] compPropValues) : base("'{0}' is required because '{1}'.")
        {
            this.TargetProp = new PropertyNameValues()
            {
                PropName = compPropName,
                CompValues = compPropValues
            };
        }

        static bool GetValue(object currentObject, string propName, out object value)
        {
            // call helper function that keeps track of which objects we've seen before
            return GetValue(currentObject, propName, out value, new HashSet<object>());
        }

        static bool GetValue(object currentObject, string propName, out object value,
                             HashSet<object> searchedObjects)
        {
            PropertyInfo propInfo = currentObject.GetType().GetProperty(propName);
            if (propInfo != null)
            {
                value = propInfo.GetValue(currentObject, null);
                return true;
            }
            // search child properties
            foreach (PropertyInfo propInfo2 in currentObject.GetType().GetProperties())
            {   // ignore indexed properties
                if (propInfo2.GetIndexParameters().Length == 0)
                {
                    object newObject = propInfo2.GetValue(currentObject, null);
                    if (newObject != null && searchedObjects.Add(newObject) &&
                        GetValue(newObject, propName, out value, searchedObjects))
                        return true;
                }
            }
            // property not found here
            value = null;
            return false;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {


            object compPropVal = null;
            GetValue(validationContext.ObjectInstance, TargetProp.PropName, out compPropVal);

            //PropertyInfo compareProp = GetValue( validationContext.ObjectType.GetProperty(TargetProp.ObjectName);
            //var compPropVal = compareProp.GetValue(validationContext.ObjectInstance, null);

            string compPropValAsString = compPropVal?.ToString().ToLower() ?? "";



            var matches = TargetProp.CompValues.Where(v => v.ToLower() == compPropValAsString);

            bool needsValue = matches.Any();

            if (needsValue)
            {
                if (value == null || value.ToString() == "" || value.ToString() == "-1")
                {
                    return new ValidationResult(FormatErrorMessage(validationContext.DisplayName), new[] { validationContext.MemberName });
                }
            }

            return ValidationResult.Success;
        }

        public override string FormatErrorMessage(string name)
        {
            return string.Format(
                CultureInfo.CurrentCulture,
                base.ErrorMessageString,
                name,
                this.TargetProp.PropName);
        }
    }

    public class PropertyNameValues
    {
        public string PropName { get; set; }


        public string[] CompValues { get; set; }
    }
}
