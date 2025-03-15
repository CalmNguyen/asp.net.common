using System.ComponentModel.DataAnnotations;

namespace NNPN.Framework.Attributes
{
    public class NotHtmlTagLingoAttribute : RegularExpressionAttribute
    {
        public NotHtmlTagLingoAttribute(string errorMessage = "")
            : base(@"^(?!.*<[^>]+>).*")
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