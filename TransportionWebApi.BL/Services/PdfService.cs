using System.Globalization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.BL.Models;

namespace TransportionWebApi.BL.Services
{
    public class PdfService : IPdfService
    {
        private static readonly CultureInfo Culture =
            CultureInfo.GetCultureInfo("de-DE");

        private static readonly Color PrimaryColor =
            Color.FromRgb(30, 58, 138);

        private static readonly Color LightColor =
            Color.FromRgb(241, 245, 249);

        public byte[] GenerateOfferPdf(OfferSnapshot snapshot)
        {
            ArgumentNullException.ThrowIfNull(snapshot);

            if (!string.Equals(
                snapshot.LanguageCode,
                "de-DE",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Unsupported offer PDF language.");
            }

            var document = new Document();

            document.Info.Title = "Umzugsangebot";
            document.Info.Author = snapshot.IssuerName;
            document.Info.Subject = "Transportangebot";

            ConfigureStyles(document);

            var section = document.AddSection();

            section.PageSetup.PageFormat = PageFormat.A4;

            section.PageSetup.TopMargin =
                Unit.FromCentimeter(2);

            section.PageSetup.BottomMargin =
                Unit.FromCentimeter(2);

            section.PageSetup.LeftMargin =
                Unit.FromCentimeter(2);

            section.PageSetup.RightMargin =
                Unit.FromCentimeter(2);

            AddHeader(section, snapshot);

            AddCustomer(section, snapshot);

            AddTransport(section, snapshot);

            AddAddress(
                section,
                "Abholadresse",
                snapshot.PickupAddress);

            AddAddress(
                section,
                "Lieferadresse",
                snapshot.DeliveryAddress);

            AddItems(section, snapshot);

            AddCartItems(section, snapshot);

            AddPriceSummary(section, snapshot);

            AddFooter(section, snapshot);

            var renderer = new PdfDocumentRenderer
            {
                Document = document
            };

            renderer.RenderDocument();

            using var pdfDocument = renderer.PdfDocument;
            using var stream = new MemoryStream();

            pdfDocument.Save(stream, false);

            return stream.ToArray();
        }

        #region Styles

        private static void ConfigureStyles(Document document)
        {
            var normal = document.Styles[StyleNames.Normal]!;

            normal.Font.Name = "Arial";
            normal.Font.Size = 10;

            normal.ParagraphFormat.SpaceAfter =
                Unit.FromPoint(4);

            var heading = document.Styles[StyleNames.Heading1]!;

            heading.Font.Name = "Arial";
            heading.Font.Size = 13;
            heading.Font.Bold = true;
            heading.Font.Color = PrimaryColor;

            heading.ParagraphFormat.SpaceBefore =
                Unit.FromPoint(12);

            heading.ParagraphFormat.SpaceAfter =
                Unit.FromPoint(6);

            heading.ParagraphFormat.KeepWithNext = true;
        }

        #endregion

        #region Header

        private static void AddHeader(
            Section section,
            OfferSnapshot snapshot)
        {
            var company = section.AddParagraph(
                snapshot.IssuerName);

            company.Format.Font.Size = 22;
            company.Format.Font.Bold = true;
            company.Format.Font.Color = PrimaryColor;

            AddText(section, snapshot.IssuerAddress);
            AddText(section, snapshot.IssuerPhone);
            AddText(section, snapshot.IssuerEmail);
            AddText(section, snapshot.IssuerWebsite);

            var title = section.AddParagraph("UMZUGSANGEBOT");

            title.Format.Font.Size = 24;
            title.Format.Font.Bold = true;
            title.Format.Font.Color = PrimaryColor;

            title.Format.SpaceBefore =
                Unit.FromPoint(15);

            AddLine(
                section,
                "Angebotsnummer",
                snapshot.OfferId.ToString("D").ToUpperInvariant());

            AddLine(
                section,
                "Angebotsdatum",
                FormatDate(snapshot.OfferDate));

            AddLine(
    section,
    "Transportnummer",
    snapshot.TransportNumber);
        }

        #endregion

        #region Customer

        private static void AddCustomer(
            Section section,
            OfferSnapshot snapshot)
        {
            AddHeading(section, "Kundendaten");

            AddLine(
                section,
                "Kunde",
                snapshot.CustomerName);

            AddLine(
                section,
                "Firma",
                snapshot.CustomerCompanyName);

            AddLine(
                section,
                "E-Mail",
                snapshot.CustomerEmail);

            AddLine(
                section,
                "Telefon",
                snapshot.CustomerPhone);
        }

        #endregion

        #region Transport

        private static void AddTransport(
            Section section,
            OfferSnapshot snapshot)
        {
            AddHeading(section, "Transportinformationen");

            AddLine(
                section,
                "Geplantes Abholdatum",
                FormatDate(snapshot.TargetPickupDate));

            AddLine(
                section,
                "Geplantes Lieferdatum",
                FormatDate(snapshot.TargetDeliveryDate));
        }

        #endregion

        #region Addresses

        private static void AddAddress(
            Section section,
            string title,
            OfferAddressSnapshot address)
        {
            AddHeading(section, title);

            AddText(
                section,
                $"{address.Street} {address.HouseNumber}".Trim());

            AddText(
                section,
                $"{address.PostalCode} {address.City}".Trim());

            AddText(section, address.Country);

            AddText(section, address.AddressDetail);

            if (address.FloorNumber.HasValue)
            {
                AddLine(
                    section,
                    "Etage",
                    address.FloorNumber.Value.ToString(Culture));
            }

            AddLine(
                section,
                "Aufzug vorhanden",
                YesNo(address.HasElevator));

            if (address.HasElevator == true)
            {
                AddLine(
                    section,
                    "Aufzug geeignet",
                    YesNo(address.IsElevatorSuitable));
            }

            AddLine(
                section,
                "Außenaufzug erforderlich",
                YesNo(address.RequiresExternalLift));

            AddLine(
                section,
                "Parkmöglichkeit vorhanden",
                YesNo(address.HasParkingArea));

            AddLine(
                section,
                "Haltegenehmigung erforderlich",
                YesNo(address.RequiresParkingPermit));

            AddLine(
                section,
                "Straßensperrung erforderlich",
                YesNo(address.RequiresStreetClosure));
        }

        #endregion

        #region Transport Items

        private static void AddItems(
            Section section,
            OfferSnapshot snapshot)
        {
            AddHeading(section, "Umzugsgut");

            if (snapshot.Items.Count == 0)
            {
                section.AddParagraph(
                    "Keine Umzugsgüter angegeben.");

                return;
            }

            var table = CreateTable(
                section,
                new[] { 8.0, 3.0, 3.0, 3.0 });

            AddTableHeader(
                table,
                "Gegenstand",
                "Menge",
                "Montage",
                "Demontage");

            foreach (var item in snapshot.Items)
            {
                var row = table.AddRow();

                row.Cells[0].AddParagraph(item.Name);

                row.Cells[1].AddParagraph(
                    item.Quantity.ToString(Culture));

                row.Cells[2].AddParagraph(
                    YesNo(item.RequiresAssembly));

                row.Cells[3].AddParagraph(
                    YesNo(item.RequiresDisassembly));
            }
        }

        #endregion

        #region Cart Items

        private static void AddCartItems(
            Section section,
            OfferSnapshot snapshot)
        {
            if (snapshot.CartItems.Count == 0)
                return;

            AddHeading(
                section,
                "Zusätzliche Produkte und Leistungen");

            var table = CreateTable(
                section,
                new[] { 7.0, 7.0, 3.0 });

            AddTableHeader(
                table,
                "Bezeichnung",
                "Beschreibung",
                "Menge");

            foreach (var item in snapshot.CartItems)
            {
                var row = table.AddRow();

                row.Cells[0].AddParagraph(item.Name);

                row.Cells[1].AddParagraph(
                    FormatCartDescription(item));

                row.Cells[2].AddParagraph(
                    item.Quantity.ToString("0.##", Culture));
            }
        }

        #endregion

        #region Price Summary

        private static void AddPriceSummary(
            Section section,
            OfferSnapshot snapshot)
        {
            AddHeading(section, "Preisübersicht");

            var table = CreateTable(
                section,
                new[] { 10.0, 7.0 });

            var totalRow = table.AddRow();

            totalRow.Shading.Color = PrimaryColor;

            totalRow.Format.Font.Color = Colors.White;
            totalRow.Format.Font.Bold = true;
            totalRow.Format.Font.Size = 14;

            totalRow.TopPadding = Unit.FromPoint(10);
            totalRow.BottomPadding = Unit.FromPoint(10);

            totalRow.Cells[0].AddParagraph(
                "Gesamtangebot");

            var amount = totalRow.Cells[1].AddParagraph(
                FormatMoney(snapshot.OfferedAmount));

            amount.Format.Alignment =
                ParagraphAlignment.Right;

            if (snapshot.IsVatIncluded)
            {
                var note = section.AddParagraph(
                    "Der Gesamtpreis versteht sich inklusive MwSt.");

                note.Format.Font.Size = 9;
                note.Format.Font.Italic = true;
            }

            var thanks = section.AddParagraph(
                "Vielen Dank für Ihr Interesse. " +
                "Bei Fragen stehen wir Ihnen gerne zur Verfügung.");

            thanks.Format.SpaceBefore =
                Unit.FromPoint(15);
        }

        #endregion

        #region Footer

        private static void AddFooter(
            Section section,
            OfferSnapshot snapshot)
        {
            var footer = section.Footers.Primary
                .AddParagraph();

            footer.Format.Alignment =
                ParagraphAlignment.Center;

            footer.Format.Font.Size = 8;

            footer.Format.Font.Color =
                Color.FromRgb(100, 116, 139);

            footer.AddText(
                $"{snapshot.IssuerName} | Seite ");

            footer.AddPageField();

            footer.AddText(" von ");

            footer.AddNumPagesField();
        }

        #endregion

        #region Helpers

        private static Table CreateTable(
            Section section,
            double[] columnWidths)
        {
            var table = section.AddTable();

            table.Borders.Width =
                Unit.FromPoint(0.5);

            table.Borders.Color =
                Color.FromRgb(203, 213, 225);

            foreach (var width in columnWidths)
            {
                table.AddColumn(
                    Unit.FromCentimeter(width));
            }

            return table;
        }

        private static void AddTableHeader(
            Table table,
            params string[] columns)
        {
            var row = table.AddRow();

            row.HeadingFormat = true;
            row.Format.Font.Bold = true;
            row.Shading.Color = LightColor;

            for (var i = 0; i < columns.Length; i++)
            {
                row.Cells[i].AddParagraph(columns[i]);
            }
        }

        private static void AddHeading(
            Section section,
            string text)
        {
            section.AddParagraph(
                text,
                StyleNames.Heading1);
        }

        private static void AddText(
            Section section,
            string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                section.AddParagraph(value);
            }
        }

        private static void AddLine(
            Section section,
            string label,
            string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            var paragraph = section.AddParagraph();

            paragraph.AddFormattedText(
                $"{label}: ",
                TextFormat.Bold);

            paragraph.AddText(value);
        }

        private static string FormatDate(DateTime? date)
        {
            return date.HasValue
                ? date.Value.ToString("dd.MM.yyyy", Culture)
                : "Noch nicht festgelegt";
        }

        private static string FormatMoney(decimal amount)
        {
            return amount.ToString("N2", Culture) + " EUR";
        }

        private static string YesNo(bool? value)
        {
            return value switch
            {
                true => "Ja",
                false => "Nein",
                null => "Nicht angegeben"
            };
        }
        private static string FormatCartDescription(
    OfferCartItemSnapshot item)
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(item.Description))
            {
                parts.Add(item.Description);
            }

            if (item.TransactionType == "Sale")
            {
                parts.Add("Kauf");
            }

            if (item.TransactionType == "Rental")
            {
                parts.Add("Miete");

                if (item.RentalStartDate.HasValue &&
                    item.RentalEndDate.HasValue)
                {
                    parts.Add(
                        $"{FormatDate(item.RentalStartDate)} - " +
                        $"{FormatDate(item.RentalEndDate)}");
                }

                if (item.RentalPriceType == "Daily")
                {
                    parts.Add("Tagesmiete");
                }

                if (item.RentalPriceType == "Fixed")
                {
                    parts.Add("Pauschalmiete");
                }
            }

            return parts.Count == 0
                ? "-"
                : string.Join(" | ", parts);
        }
        #endregion
    }
}