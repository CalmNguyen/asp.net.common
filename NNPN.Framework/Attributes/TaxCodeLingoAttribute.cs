using System.ComponentModel.DataAnnotations;

namespace NNPN.Framework.Attributes
{
    public class TaxCodeLingoAttribute : RegularExpressionAttribute
    {
        public TaxCodeLingoAttribute(string errorMessage = "")
            : base(@"^[0-9]+(\-[0-9]+)?$")
        {
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ErrorMessage = errorMessage;
            }
        }

        public override string FormatErrorMessage(string name)
        {
            return string.Format(this.ErrorMessageString, name);
        }
    }
}