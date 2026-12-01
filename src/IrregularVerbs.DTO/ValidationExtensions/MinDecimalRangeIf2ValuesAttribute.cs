using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace IrregularVerbs.DTO.ValidationExtensions
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class MinDecimalRangeIf2ValuesAttribute : ValidationAttribute
    {
        public double MinValue { get; set; }

        /// <summary>
        /// Gets or sets the other property name that will be used during validation.
        /// </summary>
        /// <value>
        /// The other property name.
        /// </value>
        public string OtherProperty1 { get; private set; }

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
        public object OtherProperty1Value { get; private set; }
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
        public bool IsInverted1 { get; set; }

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
        public bool IsInverted2 { get; set; }

        public MinDecimalRangeIf2ValuesAttribute(double minValue, string otherProperty1, object otherProperty1Value, string otherProperty2, object otherProperty2Value)
        {
            this.MinValue = minValue;
            this.OtherProperty1 = otherProperty1;
            this.OtherProperty1Value = otherProperty1Value;
            this.OtherProperty2 = otherProperty2;
            this.OtherProperty2Value = otherProperty2Value;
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

                    object otherValue1 = null;

                    if (!GetValue(validationContext.ObjectInstance, this.OtherProperty1, out otherValue1))
                    {
                        return new ValidationResult(
                                string.Format(CultureInfo.CurrentCulture, "Could not find a property named '{0}'.", this.OtherProperty1), new[] { validationContext.MemberName });
                    }

                    object otherValue2 = null;
                    if (!GetValue(validationContext.ObjectInstance, this.OtherProperty2, out otherValue2))
                    {
                        return new ValidationResult(
                                string.Format(CultureInfo.CurrentCulture, "Could not find a property named '{0}'.", this.OtherProperty2), new[] { validationContext.MemberName });
                    }


                    // check if this value is actually required and validate it
                    if (!this.IsInverted1 && object.Equals(otherValue1, this.OtherProperty1Value) ||
                        this.IsInverted1 && !object.Equals(otherValue1, this.OtherProperty1Value))
                    {

                        if (!this.IsInverted2 && object.Equals(otherValue2, this.OtherProperty2Value) ||
                            this.IsInverted2 && !object.Equals(otherValue2, this.OtherProperty2Value))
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
