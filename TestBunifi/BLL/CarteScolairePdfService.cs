using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestBunifi.Model;
using Image = iText.Layout.Element.Image;

namespace TestBunifi.BLL
{
    public class CarteScolairePdfService
    {
        //public void Generate(CarteScolaireView d, string path)
        //{
        //    var pdf = new PdfDocument(new PdfWriter(path));
        //    var doc = new Document(pdf);

        //    var bgColor = new DeviceRgb(
        //        ColorTranslator.FromHtml(d.CouleurFondHex));

        //    doc.SetBackgroundColor(bgColor);

        //    Table main = new Table(2).UseAllAvailableWidth();

        //    // Photo
        //    var img = new Image(ImageDataFactory.Create(d.PhotoPath))
        //        .ScaleToFit(100, 120);

        //    main.AddCell(new Cell().Add(img).SetBorder(Border.NO_BORDER));

        //    // Infos
        //    main.AddCell(new Cell().Add(
        //        new Paragraph()
        //            .Add($"Nom : {d.NomComplet}\n")
        //            .Add($"Matricule : {d.Matricule}\n")
        //            .Add($"Classe : {d.Classe}\n")
        //            .Add($"Année : {d.Annee}")
        //    ).SetBorder(Border.NO_BORDER));

        //    doc.Add(main);

        //    doc.Close();
        //}
        public void Generate(CarteScolaireView d, string path)
        {
            var pdf = new PdfDocument(new PdfWriter(path));
            var doc = new Document(pdf);

            // Couleur de fond
            var bgColor = new DeviceRgb(ColorTranslator.FromHtml(d.CouleurFondHex));
            doc.SetBackgroundColor(bgColor);

            // Police et style
            var titleStyle = new Style()
                .SetFontSize(16)
                
                .SetFontColor(ColorConstants.WHITE);

            var infoStyle = new Style()
                .SetFontSize(12)
                .SetFontColor(ColorConstants.BLACK);

            // En-tête (nom de l’école ou titre)
            doc.Add(new Paragraph("Carte Scolaire")
                .AddStyle(titleStyle)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetMarginBottom(20));

            // Table principale
            Table main = new Table(2).UseAllAvailableWidth();

            // Photo
            var img = new Image(ImageDataFactory.Create(d.PhotoPath))
                .ScaleToFit(120, 150)
                .SetBorder(new SolidBorder(ColorConstants.BLACK, 1))
                .SetMarginRight(10);

            main.AddCell(new Cell().Add(img)
                .SetBorder(Border.NO_BORDER)
                .SetVerticalAlignment(iText.Layout.Properties.VerticalAlignment.MIDDLE));

            // Infos élève
            var infos = new Paragraph()
                .Add($"Nom : {d.NomComplet}\n")
                .Add($"Matricule : {d.Matricule}\n")
                .Add($"Classe : {d.Classe}\n")
                .Add($"Année : {d.Annee}")
                .AddStyle(infoStyle);

            main.AddCell(new Cell().Add(infos)
                .SetBorder(Border.NO_BORDER)
                .SetVerticalAlignment(iText.Layout.Properties.VerticalAlignment.MIDDLE));

            doc.Add(main);

            // Pied de page
            doc.Add(new Paragraph("Établi par l’administration")
                .SetFontSize(10)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT)
                .SetMarginTop(30));

            doc.Close();
        }
    }
}
