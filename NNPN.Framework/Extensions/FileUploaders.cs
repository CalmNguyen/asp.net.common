using Newtonsoft.Json;
using Enow.Framework.Helpers;
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Web;

namespace NNPN.Framework.Extensions
{
    public static partial class FileUploaders
    {
        private static string allowFileExt = "|.gif|.jpg|.jpeg|.bmp|.png|.doc|.docx|.xls|.xlsx|.pdf|.zip|.rar|.mp4|.mp3";
        private static string FileExtContractPrice = "|.doc|.docx|.xls|.xlsx|.pdf|.zip|.rar";
        private static string IMAGE_SERVER = AppHelpers.GetAppSetting("Enow.CDN.ServerUri");
        private static string IMAGE_SERVER_UPLOAD = string.Concat(IMAGE_SERVER, "uploadfile");

        public static FileUploadInfo UploadImageAttr(this HttpPostedFileBase fileUpload)
        {
            bool isSuccess = true;
            MemoryStream target = new MemoryStream();
            fileUpload.InputStream.CopyTo(target);
            byte[] bytes = target.ToArray();

            string msgResult = string.Empty;

            if (fileUpload != null && !string.IsNullOrEmpty(fileUpload.FileName))
            {
                string fileExt = Path.GetExtension(fileUpload.FileName).ToLower();

                if (allowFileExt.IndexOf(fileExt.ToLower()) >= 0)
                {
                    if (!fileExt.IsImageFile())
                    {
                        isSuccess = false;
                        msgResult = "File không đúng định dạng";
                    }
                }
                else
                {
                    isSuccess = false;
                    msgResult = "Định dạng file không được hỗ trợ";
                }

                if (isSuccess)
                {
                    var fileUploaded = FileUploaders.UploadFileRemoteToServer(fileUpload, bytes);

                    if (fileUploaded != null)
                    {
                        fileUploaded.IsSuccess = true;
                        fileUploaded.UploadMessage = "Đã tải file lên thành công";
                        return fileUploaded;
                    }
                    else
                    {
                        isSuccess = false;
                        msgResult = "Upload file thất bại";
                    }
                }
            }
            else
            {
                isSuccess = false;
                msgResult = "Không phải file từ website";
            }

            var msg = new FileUploadInfo();
            msg.UploadMessage = msgResult;
            msg.IsSuccess = isSuccess;

            return msg;
        }

        /// <summary>
        /// upload file co tên modifiy
        /// </summary>
        /// <param name="fileUpload"></param>
        /// <param name="fileNameInput"></param>
        /// <returns></returns>
        public static FileUploadInfo UploadFiles(this HttpPostedFileBase fileUpload, string fileNameInput)
        {
            bool isSuccess = true;
            MemoryStream target = new MemoryStream(fileUpload.ContentLength);
            fileUpload.InputStream.CopyTo(target);
            byte[] bytes = target.ToArray();

            string msgResult = string.Empty;

            if (fileUpload != null && !string.IsNullOrEmpty(fileUpload.FileName))
            {
                string fileExt = Path.GetExtension(fileUpload.FileName).ToLower();
                string fileName = !string.IsNullOrWhiteSpace(fileNameInput) ? fileNameInput + fileExt : fileUpload.FileName;

                if (allowFileExt.IndexOf(fileExt.ToLower()) >= 0)
                {
                    //if (!fileExt.IsImageFile())
                    //{
                    //    isSuccess = false;
                    //    msgResult = "File không đúng định dạng"; // Không phải là hình ảnh
                    //}
                }
                else
                {
                    isSuccess = false;
                    msgResult = "Định dạng file không được hỗ trợ";
                }

                if (isSuccess)
                {
                    var fileUploaded = FileUploaders.UploadFileRemoteToServer(fileUpload, bytes, fileName);

                    if (fileUploaded != null)
                    {
                        fileUploaded.IsSuccess = true;
                        fileUploaded.UploadMessage = "Đã tải file lên thành công";
                        return fileUploaded;
                    }
                    else
                    {
                        isSuccess = false;
                        msgResult = "Upload file thất bại";
                    }
                }
            }
            else
            {
                isSuccess = false;
                msgResult = "Không phải file từ website";
            }

            var msg = new FileUploadInfo();
            msg.UploadMessage = msgResult;
            msg.IsSuccess = isSuccess;

            return msg;
        }

        public static FileUploadInfo UploadFilesContractPrice(this HttpPostedFileBase fileUpload)
        {
            bool isSuccess = true;
            MemoryStream target = new MemoryStream();
            fileUpload.InputStream.CopyTo(target);
            byte[] bytes = target.ToArray();

            string msgResult = string.Empty;

            if (fileUpload != null && !string.IsNullOrEmpty(fileUpload.FileName))
            {
                string fileExt = Path.GetExtension(fileUpload.FileName).ToLower();

                if (FileExtContractPrice.IndexOf(fileExt.ToLower()) >= 0)
                {
                    if (!fileExt.IsFileApplication() && !fileExt.IsFileOffice())
                    {
                        isSuccess = false;
                        msgResult = "File không đúng định dạng";
                    }
                }
                else
                {
                    isSuccess = false;
                    msgResult = "Định dạng file không được hỗ trợ";
                }

                if (isSuccess)
                {
                    var fileUploaded = FileUploaders.UploadFileRemoteToServer(fileUpload, bytes);

                    if (fileUploaded != null)
                    {
                        fileUploaded.IsSuccess = true;
                        fileUploaded.UploadMessage = "Đã tải file lên thành công";
                        return fileUploaded;
                    }
                    else
                    {
                        isSuccess = false;
                        msgResult = "Upload file thất bại";
                    }
                }
            }
            else
            {
                isSuccess = false;
                msgResult = "Không phải file từ website";
            }

            var msg = new FileUploadInfo();
            msg.UploadMessage = msgResult;
            msg.IsSuccess = isSuccess;

            return msg;
        }

        public static FileUploadInfo UploadFilesApplication(this HttpPostedFileBase fileUpload)
        {
            bool isSuccess = true;
            MemoryStream target = new MemoryStream();
            fileUpload.InputStream.CopyTo(target);
            byte[] bytes = target.ToArray();

            string msgResult = string.Empty;

            if (fileUpload != null && !string.IsNullOrEmpty(fileUpload.FileName))
            {
                string fileExt = Path.GetExtension(fileUpload.FileName).ToLower();

                if (allowFileExt.IndexOf(fileExt.ToLower()) >= 0)
                {
                    if (!fileExt.IsFileApplication() && !fileExt.IsFileOffice())
                    {
                        isSuccess = false;
                        msgResult = "File không đúng định dạng"; // Không phải là hình ảnh
                    }
                }
                else
                {
                    isSuccess = false;
                    msgResult = "Định dạng file không được hỗ trợ";
                }

                if (isSuccess)
                {
                    var fileUploaded = FileUploaders.UploadFileRemoteToServer(fileUpload, bytes);

                    if (fileUploaded != null)
                    {
                        fileUploaded.IsSuccess = true;
                        fileUploaded.UploadMessage = "Đã tải file lên thành công";
                        return fileUploaded;
                    }
                    else
                    {
                        isSuccess = false;
                        msgResult = "Upload file thất bại";
                    }
                }
            }
            else
            {
                isSuccess = false;
                msgResult = "Không phải file từ website";
            }

            var msg = new FileUploadInfo();
            msg.UploadMessage = msgResult;
            msg.IsSuccess = isSuccess;

            return msg;
        }

        public static FileUploadInfo UploadFiles(this HttpPostedFileBase fileUpload)
        {
            bool isSuccess = true;
            MemoryStream target = new MemoryStream();
            fileUpload.InputStream.CopyTo(target);
            byte[] bytes = target.ToArray();

            string msgResult = string.Empty;

            if (fileUpload != null && !string.IsNullOrEmpty(fileUpload.FileName))
            {
                string fileExt = Path.GetExtension(fileUpload.FileName).ToLower();

                if (allowFileExt.IndexOf(fileExt.ToLower()) >= 0)
                {
                    if (!fileExt.IsImageFile())
                    {
                        isSuccess = false;
                        msgResult = "File không đúng định dạng"; // Không phải là hình ảnh
                    }
                }
                else
                {
                    isSuccess = false;
                    msgResult = "Định dạng file không được hỗ trợ";
                }

                if (isSuccess)
                {
                    var fileUploaded = FileUploaders.UploadFileRemoteToServer(fileUpload, bytes);

                    if (fileUploaded != null)
                    {
                        fileUploaded.IsSuccess = true;
                        fileUploaded.UploadMessage = "Đã tải file lên thành công";
                        return fileUploaded;
                    }
                    else
                    {
                        isSuccess = false;
                        msgResult = "Upload file thất bại";
                    }
                }
            }
            else
            {
                isSuccess = false;
                msgResult = "Không phải file từ website";
            }

            var msg = new FileUploadInfo();
            msg.UploadMessage = msgResult;
            msg.IsSuccess = isSuccess;

            return msg;
        }

        public static FileUploadInfo UploadFiles(this HttpPostedFile fileUpload, string fileNameInput)
        {
            bool isSuccess = true;
            MemoryStream target = new MemoryStream();
            fileUpload.InputStream.CopyTo(target);
            byte[] bytes = target.ToArray();

            string msgResult = string.Empty;

            if (fileUpload != null && !string.IsNullOrEmpty(fileUpload.FileName))
            {
                string fileExt = Path.GetExtension(fileUpload.FileName).ToLower();

                string fileName = !string.IsNullOrWhiteSpace(fileNameInput) ? fileNameInput.UnicodeToPlain(true) + fileExt : fileUpload.FileName;

                if (allowFileExt.IndexOf(fileExt.ToLower()) >= 0)
                {
                    if (!fileExt.IsImageFile())
                    {
                        isSuccess = false;
                        msgResult = "File không đúng định dạng"; // Không phải là hình ảnh
                    }
                }
                else
                {
                    isSuccess = false;
                    msgResult = "Định dạng file không được hỗ trợ";
                }

                if (isSuccess)
                {
                    var fileUploaded = UploadFileRemoteToServer(fileUpload, bytes, fileName);

                    if (fileUploaded != null)
                    {
                        fileUploaded.IsSuccess = true;
                        fileUploaded.UploadMessage = "Đã tải file lên thành công";
                        return fileUploaded;
                    }
                    else
                    {
                        isSuccess = false;
                        msgResult = "Upload file thất bại";
                    }
                }
            }
            else
            {
                isSuccess = false;
                msgResult = "Không phải file từ website";
            }

            var msg = new FileUploadInfo();
            msg.UploadMessage = msgResult;
            msg.IsSuccess = isSuccess;

            return msg;
        }

        public static FileUploadInfo UploadFileRemoteToServer(HttpPostedFileBase file, byte[] fileBytes)
        {
            string pathUploadFile = IMAGE_SERVER_UPLOAD;
            string fileExt = Path.GetExtension(file.FileName).ToLower();
            string fileName = file.FileName.Substring(0, file.FileName.Length - fileExt.Length);
            fileName = fileName.RewriteFileName();

            if (fileName.Length > 100)
            {
                fileName = fileName.Substring(0, 100);
                fileName.Trim('-');
            }

            fileName = string.Concat(fileName, fileExt);

            byte[] responseArray = UploadFiles(pathUploadFile, fileName, fileBytes);
            if (responseArray != null && responseArray.Length > 0)
            {
                string result = System.Text.Encoding.UTF8.GetString(responseArray);
                var uploadresult = JsonConvert.DeserializeObject<FileUploadInfo>(result);
                return uploadresult;
            }

            return null;
        }

        public static FileUploadInfo UploadFileRemoteToServer(HttpPostedFileBase file, byte[] fileBytes, string fileNameInput)
        {
            string pathUploadFile = IMAGE_SERVER_UPLOAD;
            string fileExt = Path.GetExtension(file.FileName).ToLower();
            string fileName = fileNameInput.Substring(0, fileNameInput.Length - fileExt.Length);
            fileName = fileName.RewriteFileName();

            if (fileName.Length > 100)
            {
                fileName = fileName.Substring(0, 100);
                fileName.Trim('-');
            }

            fileName = string.Concat(fileName, fileExt);

            byte[] responseArray = UploadFiles(pathUploadFile, fileName, fileBytes);
            if (responseArray != null && responseArray.Length > 0)
            {
                string result = System.Text.Encoding.UTF8.GetString(responseArray);
                var uploadresult = JsonConvert.DeserializeObject<FileUploadInfo>(result);
                return uploadresult;
            }

            return null;
        }

        private static FileUploadInfo UploadFileRemoteToServer(HttpPostedFile file, byte[] fileBytes, string fileNameInput)
        {

            string pathUploadFile = IMAGE_SERVER_UPLOAD;
            string fileExt = Path.GetExtension(fileNameInput).ToLower();
            string fileName = fileNameInput.Substring(0, fileNameInput.Length - fileExt.Length);
            fileName = fileName.RewriteFileName();

            if (fileName.Length > 100)
            {
                fileName = fileName.Substring(0, 100);
                fileName.Trim('-');
            }

            fileName = string.Concat(fileName, fileExt);

            byte[] responseArray = UploadFiles(pathUploadFile, fileName, fileBytes);
            if (responseArray != null && responseArray.Length > 0)
            {
                string result = System.Text.Encoding.UTF8.GetString(responseArray);
                var uploadresult = JsonConvert.DeserializeObject<FileUploadInfo>(result);
                return uploadresult;
            }

            return null;
        }

        public static byte[] UploadFiles(string address, string fileName, byte[] fileBinary)
        {
            try
            {
                var request = WebRequest.Create(address);
                request.Method = "POST";
                var boundary = "---------------------------" + DateTime.Now.Ticks.ToString("x", NumberFormatInfo.InvariantInfo);
                request.ContentType = "multipart/form-data; boundary=" + boundary;
                boundary = "--" + boundary;

                using (var requestStream = request.GetRequestStream())
                {
                    Stream stream = new MemoryStream(fileBinary);
                    // Write the files
                    var buffer = Encoding.ASCII.GetBytes(boundary + Environment.NewLine);
                    requestStream.Write(buffer, 0, buffer.Length);
                    buffer = Encoding.UTF8.GetBytes(string.Format("Content-Disposition: form-data; name=\"upload\"; filename=\"{1}\"{2}", fileName, fileName, Environment.NewLine));
                    requestStream.Write(buffer, 0, buffer.Length);
                    buffer = Encoding.ASCII.GetBytes(string.Format("Content-Type: {0}{1}{1}", "application/octet-stream", Environment.NewLine));
                    requestStream.Write(buffer, 0, buffer.Length);
                    stream.CopyTo(requestStream);
                    buffer = Encoding.ASCII.GetBytes(Environment.NewLine);
                    requestStream.Write(buffer, 0, buffer.Length);

                    var boundaryBuffer = Encoding.ASCII.GetBytes(boundary + "--");
                    requestStream.Write(boundaryBuffer, 0, boundaryBuffer.Length);
                }

                using (var response = request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var stream = new MemoryStream())
                {
                    if (responseStream != null) responseStream.CopyTo(stream);
                    return stream.ToArray();
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string GetImageCDN(this string pathImage, int width = 300, string fileType = "", string folderImageLink = "vuigheha")
        {
            bool isImage = true;
            if (fileType.IsNotNullOrEmpty())
            {
                isImage = fileType.IsImageFile();
            }

            var imgHost = IMAGE_SERVER;
            var imgLink = string.Concat(imgHost, "no-image-available.jpg");

            if (pathImage.IsNotNullOrEmpty())
            {
                if (pathImage.Contains("http://") || pathImage.Contains("https://"))
                {
                    imgLink = pathImage.GetImageLink(folderImageLink);
                }
                else
                {
                    imgLink = string.Concat(imgHost, pathImage);

                    if (width != 0 && isImage)
                    {
                        imgLink = string.Format("{0}{1}/{2}", imgHost, width, pathImage);
                    }
                }

            }

            return imgLink;
        }

        public static string GetImageLink(this string pathImage,string folder="vuigheha")
        {
            var imgHost = IMAGE_SERVER;
            var urlEscape = System.Uri.EscapeDataString(pathImage);
            string urlImage = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(urlEscape));
            var imgLink = string.Concat(imgHost, "cdn-", folder,"-", urlImage,".jpg");
            return imgLink;
        }

        public static string RewriteFileName(this string str)
        {
            str = str.Trim();
            str = ConvertVNtoEN(str).ToLower();
            str = RemoveSpecialCharacters(str);
            return System.Text.RegularExpressions.Regex.Replace(str, @"\s+", "-");
        }

        public static string ConvertVNtoEN(this string searchtext)
        {
            if (string.IsNullOrEmpty(searchtext))
            {
                return searchtext;
            }

            const string TextToFind = "áàảãạâấầẩẫậăắằẳẵặđéèẻẽẹêếềểễệíìỉĩịóòỏõọôốồổỗộơớờởỡợúùủũụưứừửữựýỳỷỹỵÁÀẢÃẠÂẤẦẨẪẬĂẮẰẲẴẶĐÉÈẺẼẸÊẾỀỂỄỆÍÌỈĨỊÓÒỎÕỌÔỐỒỔỖỘƠỚỜỞỠỢÚÙỦŨỤƯỨỪỬỮỰÝỲỶỸỴ";
            const string TextToReplace = "aaaaaaaaaaaaaaaaadeeeeeeeeeeeiiiiiooooooooooooooooouuuuuuuuuuuyyyyyAAAAAAAAAAAAAAAAADEEEEEEEEEEEIIIIIOOOOOOOOOOOOOOOOOUUUUUUUUUUUYYYYY";

            int index = -1;
            while ((index = searchtext.IndexOfAny(TextToFind.ToCharArray())) != -1)
            {
                int index2 = TextToFind.IndexOf(searchtext[index]);
                searchtext = searchtext.Replace(searchtext[index], TextToReplace[index2]);
            }

            return searchtext;
        }

        public static string RemoveSpecialCharacters(this string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == ' ')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Trim();
        }

        public static string GetFileExtensionFromMimeType(string mimeType)
        {
            if (mimeType == null)
                return null;

            string[] parts = mimeType.Split('/');
            string lastPart = parts[parts.Length - 1];
            switch (lastPart)
            {
                case "pjpeg":
                    lastPart = "jpg";
                    break;

                case "x-png":
                    lastPart = "png";
                    break;

                case "x-icon":
                    lastPart = "ico";
                    break;
            }
            return lastPart;
        }

        public static byte[] FileToByteArray(string fileName)
        {
            byte[] buffer = null;
            try
            {
                // Open file for reading
                System.IO.FileStream _FileStream = new System.IO.FileStream(fileName, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                // attach filestream to binary reader
                System.IO.BinaryReader _BinaryReader = new System.IO.BinaryReader(_FileStream);
                // get total byte length of the file
                long _TotalBytes = new System.IO.FileInfo(fileName).Length;
                // read entire file into buffer
                buffer = _BinaryReader.ReadBytes((Int32)_TotalBytes);
                // close file reader
                _FileStream.Close();
                _FileStream.Dispose();
                _BinaryReader.Close();
            }
            catch (Exception _Exception)
            {
                // Error
                Console.WriteLine("Exception caught in process: {0}", _Exception.ToString());
            }
            return buffer;
        }

        public static void SaveBytesToFile(string fileName, byte[] bytesToWrite)
        {
            if (fileName != null && fileName.Length > 0 && bytesToWrite != null)
            {
                if (!Directory.Exists(Path.GetDirectoryName(fileName)))
                    Directory.CreateDirectory(Path.GetDirectoryName(fileName));

                FileStream file = File.Create(fileName);
                file.Write(bytesToWrite, 0, bytesToWrite.Length);
                file.Close();
            }
        }

        public static FileUploadType GetFileType(string ext)
        {
            FileUploadType type = FileUploadType.Unknown;
            switch (ext)
            {
                case ".jpg":
                case ".jpeg":
                case ".png":
                case ".gif":
                case ".bmp":
                    type = FileUploadType.Image;
                    break;

                case ".xls":
                case ".xlsx":
                case ".ppt":
                case ".pptx":
                case ".doc":
                case ".docx":
                    type = FileUploadType.Office;
                    break;

                case ".pdf":
                case ".zip":
                case ".rar":
                    type = FileUploadType.Application;
                    break;

                case ".mp4":
                case ".flv":
                case ".avi":
                    type = FileUploadType.Video;
                    break;

                case ".mp3":
                case ".wma":
                    type = FileUploadType.Music;
                    break;

                default:
                    type = FileUploadType.Unknown;
                    break;
            }

            return type;
        }

        public static bool IsImageFile(this string ext)
        {
            return FileUploaders.GetFileType(ext).Equals(FileUploadType.Image);
        }

        public static bool IsFileApplication(this string ext)
        {
            return FileUploaders.GetFileType(ext).Equals(FileUploadType.Application);
        }

        public static bool IsFileOffice(this string ext)
        {
            return FileUploaders.GetFileType(ext).Equals(FileUploadType.Office);
        }

        public static bool IsFileAllowed(this string ext)
        {
            var type = false;
            switch (ext.ToLower())
            {
                case ".jpg":
                case ".jpeg":
                case ".png":
                case ".gif":
                case ".bmp":

                case ".mp4":
                case ".flv":
                case ".avi":

                case ".xls":
                case ".xlsx":
                case ".ppt":
                case ".pptx":
                case ".doc":
                case ".docx":

                case ".pdf":
                case ".zip":
                case ".rar":
                case ".mp3":
                case ".wma":
                    type = true;
                    break;

                default:
                    type = false;
                    break;
            }
            return type;
        }

        public static FileUploadInfo CheckFileDimension(HttpPostedFileBase fileUpload, int width = 50, int height = 50)
        {
            bool isSuccess = true;
            string msgResult = string.Empty;

            if (fileUpload != null)
            {
                string fileExt = Path.GetExtension(fileUpload.FileName);
                fileExt = !string.IsNullOrEmpty(fileExt) ? fileExt.ToLower() : fileExt;

                if (fileExt != null && allowFileExt.IndexOf(fileExt, StringComparison.Ordinal) >= 0)
                {
                    if (!fileExt.IsImageFile())
                    {
                        isSuccess = false;
                        msgResult = "File không đúng định dạng hình ảnh"; // Không phải là hình ảnh
                    }
                }
                else
                {
                    isSuccess = false;
                    msgResult = "Định dạng file không được hỗ trợ";
                }

                if (isSuccess)
                {
                    using (System.Drawing.Image myImage = System.Drawing.Image.FromStream(fileUpload.InputStream))
                    {
                        if (myImage.Width != width || myImage.Height != height)
                        {
                            isSuccess = false;
                            msgResult = "Hình ảnh không đúng kích thước " + width + "x" + height + "px";
                        }
                    }
                }
            }
            else
            {
                isSuccess = false;
                msgResult = "Không phải file từ website";
            }

            var msg = new FileUploadInfo
            {
                UploadMessage = msgResult,
                IsSuccess = isSuccess
            };

            return msg;
        }
    }

    public enum FileUploadType
    {
        Application,
        Office,
        Image,
        Video,
        Music,
        Unknown
    }

    public partial class FileUploadInfo
    {
        public string UploadMessage { get; set; }

        public bool IsSuccess { get; set; }

        public string FileUrl { get; set; }

        public string FileName { get; set; }

        public long Length { get; set; }

        public string FileType { get; set; }
    }
}
