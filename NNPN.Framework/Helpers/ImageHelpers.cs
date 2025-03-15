using NNPN.Framework.Helpers.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace NNPN.Framework.Helpers
{
    public static class ImageHelpers
    {
        public static byte[] GetImageProcess(string LinkHinh, List<DataPositionImageModel> listDatas = null)
        {
            //Lấy hình ảnh từ link

            WebClient wc = new WebClient();

            #region Xử lý ảnh nền

            byte[] originalData = wc.DownloadData(LinkHinh);
            MemoryStream stream = new MemoryStream(originalData);

            var bitmap = new Bitmap(stream);
            var g = Graphics.FromImage(bitmap);

            // Thiết lập chống nhiễu và răng cưa
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;


            #endregion

            if (listDatas != null)
            {
                var listTexts = listDatas.Where(m => m.TypeData == 2).ToList();
                var listImages = listDatas.Where(m => m.TypeData == 1).ToList();

                //In Hình
                if (listImages != null && listImages.Count > 0)
                {
                    foreach (var data in listImages)
                    {
                        byte[] originalAvata = wc.DownloadData(data.DataValue);
                        MemoryStream streamAvata = new MemoryStream(originalAvata);

                        var imageAvata = new Bitmap(streamAvata);
                        g.DrawImage(imageAvata, data.Left, data.Top, data.Width, data.Height);
                    }
                }

                //In text
                if (listTexts != null && listTexts.Count > 0)
                {
                    foreach (var data in listTexts)
                    {
                        //Font
                        data.FontName = data.FontName.IsNotNullOrEmpty() ? data.FontName : "Comic Sans MS";
                        Font fontText = data.IsBold ? new Font(data.FontName, data.Size, FontStyle.Bold) : new Font(data.FontName, data.Size);

                        //Color
                        data.Color = data.Color.IsNotNullOrEmpty() ? data.Color : "Orchid";
                        Color colorText = Color.FromName(data.Color);

                        // Vẽ chữ trên ????????????????????????????????
                        var sizeTextTop = g.MeasureString(data.DataValue, fontText);

                        //Format string
                        StringFormat sf = new StringFormat();
                        //sf.LineAlignment = StringAlignment.Center;

                        sf.Alignment = StringAlignment.Center;
                        // Create point for upper-left corner of drawing.
                        g.DrawString(data.DataValue, fontText, new SolidBrush(colorText), new RectangleF() { Height = data.Height, Width = data.Width, X = data.Left, Y = data.Top }, sf);
                    }
                }

            }

            //Lưu hình dạng chất lượng thấp
            var ms = new MemoryStream();
            //bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);

            //Lưu hình dạng file có quality
            ImageCodecInfo jgpEncoder = GetEncoder(ImageFormat.Jpeg);

            // Create an Encoder object based on the GUID
            // for the Quality parameter category.
            System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;

            // Create an EncoderParameters object.
            // An EncoderParameters object has an array of EncoderParameter
            // objects. In this case, there is only one
            // EncoderParameter object in the array.

            EncoderParameters myEncoderParameters = new EncoderParameters(1);
            myEncoderParameters.Param[0] = new EncoderParameter(myEncoder, 100L);

            //EncoderParameters myEncoderParameters = new EncoderParameters(3);
            //myEncoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 100L);
            //myEncoderParameters.Param[1] = new EncoderParameter(System.Drawing.Imaging.Encoder.ScanMethod, (int)EncoderValue.ScanMethodInterlaced);
            //myEncoderParameters.Param[2] = new EncoderParameter(System.Drawing.Imaging.Encoder.RenderMethod, (int)EncoderValue.RenderProgressive);

            //Trả về byte, ko lưu liền
            //bitmap.Save(@"c:\TestPhotoQualityHundred.jpg", jgpEncoder, myEncoderParameters);
            bitmap.Save(ms, jgpEncoder, myEncoderParameters);

            var imageBytes = ms.GetBuffer();

            bitmap.Dispose();
            ms.Dispose();
            stream.Dispose();
            g.Dispose();
            return imageBytes;
        }

        #region Privates

        public static ImageCodecInfo GetEncoder(ImageFormat format)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                {
                    return codec;
                }
            }
            return null;
        }

        #endregion Privates
    }

    public class DataPositionImageModel
    {
        //Type Data: 1 Image, 2 Text
        public int TypeData { get; set; }

        public string DataValue { get; set; }
        public int Top { get; set; }
        public int Left { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        //For text
        public bool IsBold { get; set; }
        public int Size { get; set; }
        public string FontName { get; set; }
        public string Color { get; set; }
    }
}
