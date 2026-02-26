using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestBunifi.BLL
{
    public static class QRCodeHelper
    {
        public static Image Generate(string text)
        {
            var gen = new QRCodeGenerator();
            var data = gen.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            var qr = new QRCode(data);
            return qr.GetGraphic(5);
        }
    }
}
