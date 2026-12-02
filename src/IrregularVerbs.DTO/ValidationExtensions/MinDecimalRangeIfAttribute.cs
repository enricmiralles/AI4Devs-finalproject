using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace IrregularVerbs.DTO.ValidationExtensions
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class MinDecimalRangeIfAttribute : ValidationAttribute
    {
        public double MinValue { get; set; }

        /// <summary>
        /// Gets or sets the other property name that will be used during validation.
        /// </summary>
        /// <value>
        /// The other property name.
        /// </value>
        public string OtherProperty { get; private set; }

        /// <summary>
        /// Gets or sets the display name of the other property.
        /// </summary>
        /// <value>
        /// The display name of the other property.
        /// </value>
        public string OtherPropertyDisplayName { get; set; }

        /// <summary>
        /// Gets or sets the other property value that will be relevant for validation.
        /// </summary>
        /// <value>
        /// The other property value.
        /// </value>
        public object OtherPropertyValue { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether other property's value should match or differ from provided other property's value (default is <c>false</c>).
        /// </summary>
        /// <value>
        ///   <c>true</c> if other property's value validation should be inverted; otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// How this works
        /// - true: validated property is required when other property doesn't equal provided value
        /// - false: validated property is required when other property matches provided value
        /// </remarks>
        public bool IsInverted { get; set; }

        public MinDecimalRangeIfAttribute(double minValue, string otherProperty, object otherPropertyValue)
        {
            this.MinValue = minValue;
            this.OtherProperty = otherProperty;
            this.OtherPropertyValue = otherPropertyValue;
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

                    object otherValue = null;

                    if (!GetValue(validationContext.ObjectInstance, this.OtherProperty, out otherValue))
                    {
                        return new ValidationResult(
                                string.Format(CultureInfo.CurrentCulture, "Could not find a property named '{0}'.", this.OtherProperty), new[] { validationContext.MemberName });
                    }


                    // check if this value is actually required and validate it
                    if (!this.IsInverted && object.Equals(otherValue, this.OtherPropertyValue) ||
                        this.IsInverted && !object.Equals(otherValue, this.OtherPropertyValue))
                    {


                        double valor = double.Parse(value.ToString());

                        if (valor <= MinValue)
                        {
                            return new ValidationResult(this.FormatErrorMessage(validationContext.DisplayName), new[] { validationContext.MemberName });
                        }
                        else
                        {
                            return ValidationResult.Success;
                        }
                    }
                    else
                    {
                        //Si no comple la condición, no es necesario validar el valor, por lo que se considera válido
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
                name,
                this.MinValue
                );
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

    }
}
