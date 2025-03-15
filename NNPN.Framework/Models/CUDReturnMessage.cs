using System;

namespace NNPN.Framework.Models
{
    //[Serializable]
    public class ReturnMessage
    {
        public ReturnMessage()
        {
            ID = -1;
            Message = string.Empty;
        }

        public ReturnMessage(int id, string msg)
        {
            this.ID = id;
            this.Message = msg;
        }

        public int ID { get; set; }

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