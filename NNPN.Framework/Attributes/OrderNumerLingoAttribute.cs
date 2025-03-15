using System.ComponentModel.DataAnnotations;

namespace NNPN.Framework.Attributes
{
    public class OrderNumerLingoAttribute : RegularExpressionAttribute
    {
        public OrderNumerLingoAttribute(string errorMessage = "")
            : base(@"\d{5,8}-\d{8,10}")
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