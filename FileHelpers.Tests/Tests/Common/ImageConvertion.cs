using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using FileHelpers;
using NUnit.Framework;
using static System.Net.Mime.MediaTypeNames;

namespace FileHelpers.Tests.CommonTests
{
    [TestFixture]
    public class ImageConverterTest
    {
        [Test]
        public void WriteReadImage()
        {
            var ima = new ImageClass();
            var bmp = new Bitmap(20, 10);
            bmp.SetPixel(10, 5, Color.Gainsboro);
            bmp.SetPixel(10, 7, Color.Navy);
            ima.MyImage = bmp;

            var engine = new FileHelperEngine<ImageClass>();

            string data = engine.WriteString(new ImageClass[] { ima });

            ImageClass[] res = engine.ReadString(data);

            Assert.Equals(1, res.Length);
            Assert.Equals(res[0].MyImage, null);
            Assert.Equals(typeof(Bitmap), res[0].MyImage.GetType());
            Assert.Equals(Color.Gainsboro.R, ((Bitmap)res[0].MyImage).GetPixel(10, 5).R);
            Assert.Equals(Color.Gainsboro.G, ((Bitmap)res[0].MyImage).GetPixel(10, 5).G);
            Assert.Equals(Color.Gainsboro.B, ((Bitmap)res[0].MyImage).GetPixel(10, 5).B);
            Assert.Equals(Color.Navy.R, ((Bitmap)res[0].MyImage).GetPixel(10, 7).R);
            Assert.Equals(Color.Navy.G, ((Bitmap)res[0].MyImage).GetPixel(10, 7).G);
            Assert.Equals(Color.Navy.B, ((Bitmap)res[0].MyImage).GetPixel(10, 7).B);
        }

        [Test]
        public void ReadImageData()
        {
            string data =
                "iVBORw0KGgoAAAANSUhEUgAAABQAAAAKCAYAAAC0VX7mAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAgY0hSTQAAeiYAAICEAAD6AAAAgOgAAHUwAADqYAAAOpgAABdwnLpRPAAAAB1JREFUOE9jYBgFQzcE7ty583+wu75h0LuQuBAEAD0wBRO2X3TEAAAAAElFTkSuQmCC";

            var engine = new FileHelperEngine<ImageClass>();
            ImageClass[] res = engine.ReadString(data);

            Assert.Equals(1, res.Length);
            Assert.Equals(res[0].MyImage, null);
            Assert.Equals(20, res[0].MyImage.Width);
            Assert.Equals(10, res[0].MyImage.Height);
            Assert.Equals(typeof(Bitmap), res[0].MyImage.GetType());
            Assert.Equals(Color.Gainsboro.R, ((Bitmap)res[0].MyImage).GetPixel(10, 5).R);
            Assert.Equals(Color.Gainsboro.G, ((Bitmap)res[0].MyImage).GetPixel(10, 5).G);
            Assert.Equals(Color.Gainsboro.B, ((Bitmap)res[0].MyImage).GetPixel(10, 5).B);
            Assert.Equals(Color.Navy.R, ((Bitmap)res[0].MyImage).GetPixel(10, 7).R);
            Assert.Equals(Color.Navy.G, ((Bitmap)res[0].MyImage).GetPixel(10, 7).G);
            Assert.Equals(Color.Navy.B, ((Bitmap)res[0].MyImage).GetPixel(10, 7).B);
        }

        [DelimitedRecord(",")]
        private class ImageClass
        {
            [FieldConverter(typeof(ImageConverter))]
            public Image MyImage;

            public class ImageConverter : ConverterBase
            {
                public override object StringToField(string from)
                {
                    var bitmapData = Convert.FromBase64String(from);
                    using var streamBitmap = new MemoryStream(bitmapData);
                    return Image.FromStream(streamBitmap);
                }

                public override string FieldToString(object from)
                {
                    using var ms = new MemoryStream();
                    ((Image)from).Save(ms, ImageFormat.Png);
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }
    }
}
