
using iText.IO.Image;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace images_to_pdf
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("What is directory with all images (jpg and png)?");
            string MainImagePath = Console.ReadLine();

            var imageFiles = Directory.GetFiles(@"" + MainImagePath + "", "*.*", SearchOption.AllDirectories).Where(x => x.EndsWith(".jpg") || x.EndsWith(".png"));


            foreach (var file in imageFiles)
            {
                var PDFName = @"" + MainImagePath + "\\" + System.IO.Path.GetFileNameWithoutExtension(file) + ".pdf";
                if (File.Exists(PDFName))
                {
                    File.Delete(PDFName);
                }
                using (var stream = new FileStream(PDFName, FileMode.Create, FileAccess.Write, FileShare.None))
                {

                    PdfWriter writer = new PdfWriter(stream);

                    PdfDocument pdfdocument = new PdfDocument(writer);
                    Document document = new Document(pdfdocument);

                    ImageData imageData = ImageDataFactory.Create(@"" + file + "");
                    Image pdfimg = new Image(imageData);



                    if (pdfimg.GetImageWidth() < PageSize.A4.GetWidth() && pdfimg.GetImageHeight() < PageSize.A4.GetHeight())
                    {
                        float x = (PageSize.A4.GetWidth() - pdfimg.GetImageScaledWidth()) / 2;
                        float y = (PageSize.A4.GetHeight() - pdfimg.GetImageScaledHeight()) / 2;
                        pdfimg.SetFixedPosition(x, y);
                    }
                    document.Add(pdfimg);
                    document.Close();
                }
            }

        }


    }
}

