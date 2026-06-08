using System;

namespace NNPN.Framework.Models
{
    //[Serializable]
    public class ReturnMessage
    {
        public ReturnMessage()
        {
            Id = -1;
            Message = string.Empty;
        }

        public ReturnMessage(int id, string msg)
        {
            this.Id = id;
            this.Message = msg;
        }

        public int Id { get; set; }

        private string _message;

        public string Message
        {
            get
            {
                return _message;
            }
            set
            {
                _message = value;
            }
        }
    }
}