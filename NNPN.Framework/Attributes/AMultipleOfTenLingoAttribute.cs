using System;
using System.ComponentModel.DataAnnotations;

namespace NNPN.Framework.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false)]
    public class AMultipleOfTenLingoAttribute : ValidationAttribute
    {
        #region Fields

        private readonly ValidationResult failure;
        private readonly ValidationResult success;

        #endregion Fields

        #region Ctor

        public AMultipleOfTenLingoAttribute(string Message = null)
            : base()
        {
            if (Message != null)
            {
                ErrorMessage = Message;
            }

            if (string.IsNullOrEmpty(ErrorMessage))
            {
                this.failure = new ValidationResult(String.Empty);
            }
            else
            {
                this.failure = new ValidationResult(ErrorMessage);
            }

            this.success = ValidationResult.Success;
        }

        #endregion Ctor

        #region Methods

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value != null)
            {
                int _value = int.Parse(value.ToString());

                if (_value % 10 > 0)
                {
                    return failure;
                }
            }

            return success;
        }

        #endregion Methods
    }
}