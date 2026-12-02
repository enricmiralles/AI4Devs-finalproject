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
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public sealed class RequiredIf2ValuesAttribute : ValidationAttribute
    {
        #region Properties

        /// <summary>
        /// Gets or sets the other property name that will be used during validation.
        /// </summary>
        /// <value>
        /// The other property name.
        /// </value>
        public string OtherProperty1 { get; private set; }



        /// <summary>
        /// Gets or sets the other property value that will be relevant for validation.
        /// </summary>
        /// <value>
        /// The other property value.
        /// </value>
        public object OtherProperty1Value { get; private set; }


        /// <summary>
        /// Gets or sets the other property name that will be used during validation.
        /// </summary>
        /// <value>
        /// The other property name.
        /// </value>
        public string OtherProperty2 { get; private set; }



        /// <summary>
        /// Gets or sets the other property value that will be relevant for validation.
        /// </summary>
        /// <value>
        /// The other property value.
        /// </value>
        public object OtherProperty2Value { get; private set; }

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
        public bool IsInvertedProperty1 { get; set; }

        public bool IsInvertedProperty2 { get; set; }

        public bool AllowBlank { get; set; }

        public bool AllowNegative { get; set; }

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
        public RequiredIf2ValuesAttribute(string otherProperty1, object otherPropertyValue1, string otherProperty2, object otherPropertyValue2)
            : base("'{0}' is required because '{1}' has a value {3}'{2}'.")
        {
            this.OtherProperty1 = otherProperty1;
            this.OtherProperty1Value = otherPropertyValue1;
            this.OtherProperty2 = otherProperty2;
            this.OtherProperty2Value = otherPropertyValue2;
            this.IsInvertedProperty1 = false;
            this.IsInvertedProperty2 = false;
            this.AllowBlank = true;
            this.AllowNegative = true;
        }

        #endregion

        /// <summary>
        /// Applies formatting to an error message, based on the data field where the error occurred.
        /// </summary>
        /// <param name="name">The name to include in the formatted message.</param>
        /// <returns>
        /// An instance of the formatted error message.
        /// </returns>
        public override string FormatErrorMessage(string name)
        {
            return string.Format(
                CultureInfo.CurrentCulture,
                base.ErrorMessageString,
                name,
                this.OtherProperty1,
                this.OtherProperty1Value,
                this.IsInvertedProperty1 ? "other than " : "of ");
        }


        private object _typeId = new object();
        public override object TypeId
        {
            get
            {
                return this._typeId;
            }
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



            object otherValue1 = null;

            if (!GetValue(validationContext.ObjectInstance, this.OtherProperty1, out otherValue1))
            {
                return new ValidationResult(
                        string.Format(CultureInfo.CurrentCulture, "Could not find a property named '{0}'.", this.OtherProperty1)
                        , new[] { validationContext.MemberName });
            }

            object otherValue2 = null;

            if (!GetValue(validationContext.ObjectInstance, this.OtherProperty2, out otherValue2))
            {
                if (!String.IsNullOrEmpty(this.OtherProperty2))
                {
                    return new ValidationResult(
                            string.Format(CultureInfo.CurrentCulture, "Could not find a property named '{0}'.", this.OtherProperty2)
                            , new[] { validationContext.MemberName });
                }
            }


            // check if this value is actually required and validate it
            if (
                    ((!this.IsInvertedProperty1 && ComprarValores(otherValue1, this.OtherProperty1Value)) || (this.IsInvertedProperty1 && !ComprarValores(otherValue1, this.OtherProperty1Value)))
                &&
                    ((!this.IsInvertedProperty2 && ComprarValores(otherValue2, this.OtherProperty2Value)) || (this.IsInvertedProperty2 && !ComprarValores(otherValue2, this.OtherProperty2Value)))
                )

            {
                if (value == null || (!AllowBlank && value.ToString() == ""))
                {
                    return new ValidationResult(this.FormatErrorMessage(validationContext.DisplayName), new[] { validationContext.MemberName });
                }

                if (!AllowNegative)
                {
                    try
                    {
                        double valordbl = 0;
                        double.TryParse(value.ToString(), out valordbl);

                        if (valordbl < 0)
                        {
                            return new ValidationResult(this.FormatErrorMessage(validationContext.DisplayName), new[] { validationContext.MemberName });
                        }
                    }
                    catch { }
                }
                // additional check for strings so they're not empty
                string val = value as string;
                if (val != null && val.Trim().Length == 0)
                {
                    return new ValidationResult(this.FormatErrorMessage(validationContext.DisplayName), new[] { validationContext.MemberName });
                }
            }

            return ValidationResult.Success;
        }

        private static bool ComprarValores(object val1, object val2)
        {
            string val1str = "";

            if (val1 != null)
            {
                val1str = val1.ToString().ToLower();
            }

            string val2str = "";

            if (val2 != null)
            {
                val2str = val2.ToString().ToLower();
            }
            return val1str == val2str;

        }

        static bool GetValue(object currentObject, string propName, out object value)
        {
            // call helper function that keeps track of which objects we've seen before
            return GetValue(currentObject, propName, out value, new HashSet<object>());
        }

        static bool GetValue(object currentObject, string propName, out object value,
                             HashSet<object> searchedObjects)
        {
            if (!String.IsNullOrEmpty(propName))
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
            else
            {
                value = null;
                return false;
            }
        }

    }
}
