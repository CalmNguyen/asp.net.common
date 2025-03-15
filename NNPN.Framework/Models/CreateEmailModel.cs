namespace NNPN.Framework.Models
{
    public class AttachmentUrlModel
    {
        public string Attactment { get; set; }
        public string FileName { get; set; }
    }

    public class CreateEmailReq
    {
        public string EmailSubject { get; set; }
        public Dictionary<string, string> DictionaryEmailContent { get; set; }
        public int TemplateEmailId { get; set; }
        public List<AttachmentUrlModel> LstAttachments { get; set; }

        public string EmailSend { get; set; }
        public string EmailCC { get; set; }

        public DateTime RequestDate { get; set; }
    }

    public class CreateEmailModel
    {
        public int Code { get; set; }
        public string Message { get; set; }

        public string SystemMessage { get; set; }
        public ReturnMessage Data { get; set; }

        public bool IsSuccess
        {
            get
            {
                return this.Code.Equals(200);
            }
        }
    }
}