using System.ComponentModel.DataAnnotations;

namespace NNPN.Framework.Attributes
{
    public class TextLingoAttribute : RegularExpressionAttribute
    {
        public TextLingoAttribute(string errorMessage = "")
            : base(@"[a-zA-Z0-9]+")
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