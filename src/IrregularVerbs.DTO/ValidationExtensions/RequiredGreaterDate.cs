using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace IrregularVerbs.DTO.ValidationExtensions
{
    /// <summary>
    /// Provides conditional validation based on related property value.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class RequiredGreaterDate : ValidationAttribute
    {
        #region Properties

        /// <summary>
        /// Gets or sets the other property name that will be used during validation.
        /// </summary>
        /// <value>
        /// The other property name.
        /// </value>
        public string OtherProperty { get; private set; }


        /// <summary>
        /// Gets or sets a value indicating whether values equal to the comparison target are allowed.
        /// </summary>
        public bool AllowEqual { get; set; }

        /// <summary>
        /// Gets a value that indicates whether the attribute requires validation context.
        /// </summary>
        /// <returns><c>true</c> if the attribute requires validation context; otherwise, <c>false</c>.</returns>
        public override bool RequiresValidationContext
        {
            get { return true; }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="RequiredIfAttribute"/> class.
        /// </summary>
        /// <param name="otherProperty">The other property.</param>
        /// <param name="otherPropertyValue">The other property value.</param>
        public RequiredGreaterDate(string otherProperty)
            : base("'{0}' is required because '{1}' has a value {3}'{2}'.")
        {
            this.OtherProperty = otherProperty;
        }

        #endregion

        /// <summary>
        /// Applies formatting to an error message, based on the data field where the error occurred.
        /// </summary>
        /// <param name="name">The name to include in the formatted message.</param>
        /// <returns>
        /// An instance of the formatted error message.
        /// </returns>
        public string FormatErrorMessage(string name, string otherName)
        {
            return string.Format(
                CultureInfo.CurrentCulture,
                base.ErrorMessageString,
                name,
                otherName , "lower than ");
        }

        /// <summary>
        /// Validates the specified value with respect to the current validation attribute.
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <param name="validationContext">The context information about the validation operation.</param>
        /// <returns>
        /// An instance of the <see cref="T:System.ComponentModel.DataAnnotations.ValidationResult" /> class.
        /// </returns>
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (validationContext == null)
            {
                throw new ArgumentNullException("validationContext");
            }

            //PropertyInfo otherProperty = validationContext.ObjectType.GetProperty(this.OtherProperty);
            //if (otherProperty == null)
            //{
            //    return new ValidationResult(
            //        string.Format(CultureInfo.CurrentCulture, "Could not find a property named '{0}'.", this.OtherProperty));
            //}

            //object otherValue = otherProperty.GetValue(validationContext.ObjectInstance);


            object otherValue = null;

            if (!GetValue(validationContext.ObjectInstance, this.OtherProperty, out otherValue))
            {
                return new ValidationResult(
                        string.Format(CultureInfo.CurrentCulture, "Could not find a property named '{0}'.", this.OtherProperty), new[] { validationContext.MemberName });
            }

            DateTime? otherDate = null;
                
            try
            {
                if(!String.IsNullOrEmpty(otherValue.ToString()))
                {
                    otherDate = DateTime.Parse(otherValue.ToString());
                }
            }
            catch { }


            DateTime? date = null;
            try
            {
                if (!String.IsNullOrEmpty(value.ToString()))
                {
                    date = DateTime.Parse(value.ToString());
                }
            }
            catch { }

            if (!date.HasValue || !otherDate.HasValue)
                return ValidationResult.Success;


            if(date > otherDate)
            {
                return ValidationResult.Success;
            }
            else
            {
                if(date.Value.Date == otherDate.Value.Date && AllowEqual)
                {
                    return ValidationResult.Success;
                }
                else
                {

                    var otherPropertyInfo = validationContext.ObjectType.GetProperty(this.OtherProperty);
                    var otherPropertyDisplayName = otherPropertyInfo.GetCustomAttributes(typeof(DisplayAttribute), true);
                    var otherDisplayName = this.OtherProperty; // fallback si no hay display name

                    if (otherPropertyDisplayName.Length > 0)
                    {
                        otherDisplayName = ((DisplayAttribute)otherPropertyDisplayName[0]).GetName();
                    }

                    return new ValidationResult(this.FormatErrorMessage(validationContext.DisplayName, otherDisplayName), new[] { validationContext.MemberName });
                }
            }
            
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
