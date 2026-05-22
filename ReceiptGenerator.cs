using System;
using System.Diagnostics;
using System.IO;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.IO.Font.Constants;

namespace Eye_Clinic_Management_System
{
    public static class ReceiptGenerator
    {
        public static void GenerateAndOpen(
            string productName,
            int quantity,
            decimal unitPrice,
            decimal totalAmount,
            string referenceNo,
            string customerName = "Walk-in Customer")
        {
            string folder = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "Eye Clinic Receipts");

            Directory.CreateDirectory(folder);

            string fileName = $"Receipt_{referenceNo}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            string filePath = System.IO.Path.Combine(folder, fileName);

            // ── Fonts ─────────────────────────────────────────────────────────
            PdfFont fontRegular = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            PdfFont fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            PdfFont fontItalic = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_OBLIQUE);

            // ── Colors ────────────────────────────────────────────────────────
            DeviceRgb navy = new DeviceRgb(30, 58, 95);
            DeviceRgb lightBlue = new DeviceRgb(232, 240, 250);
            DeviceRgb gray = new DeviceRgb(150, 150, 150);
            DeviceRgb lineGray = new DeviceRgb(210, 220, 235);
            DeviceRgb white = new DeviceRgb(255, 255, 255);
            DeviceRgb darkText = new DeviceRgb(50, 50, 50);

            using (PdfWriter writer = new PdfWriter(filePath))
            using (PdfDocument pdf = new PdfDocument(writer))
            {
                pdf.SetDefaultPageSize(PageSize.A5);
                Document doc = new Document(pdf);
                doc.SetMargins(40, 40, 40, 40);

                // ── Clinic Name ───────────────────────────────────────────────
                doc.Add(new Paragraph("VISIONARY EYE CLINIC")
                    .SetFont(fontBold).SetFontSize(20)
                    .SetFontColor(navy)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(4));

                doc.Add(new Paragraph("Your Vision, Our Mission")
                    .SetFont(fontRegular).SetFontSize(9)
                    .SetFontColor(gray)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(2));

                doc.Add(new Paragraph("123 Clarity Street, Calinog, Iloilo  |  Tel: (033) 123-4567  |  eyeclinic@email.com")
                    .SetFont(fontRegular).SetFontSize(7)
                    .SetFontColor(gray)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(10));

                // ── Navy Divider ──────────────────────────────────────────────
                Table divider = new Table(UnitValue.CreatePercentArray(new float[] { 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(10);
                Cell divCell = new Cell()
                    .SetBackgroundColor(navy)
                    .SetHeight(3)
                    .SetBorder(Border.NO_BORDER);
                divider.AddCell(divCell);
                doc.Add(divider);

                // ── Receipt Label ─────────────────────────────────────────────
                doc.Add(new Paragraph("OFFICIAL SALES RECEIPT")
                    .SetFont(fontBold).SetFontSize(11)
                    .SetFontColor(navy)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(10));

                // ── Info Grid ─────────────────────────────────────────────────
                Table infoTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(10);

                void AddInfoRow(string label, string value)
                {
                    infoTable.AddCell(new Cell()
                        .Add(new Paragraph(label).SetFont(fontRegular).SetFontSize(8).SetFontColor(gray))
                        .SetBorder(Border.NO_BORDER)
                        .SetPaddingBottom(3));

                    infoTable.AddCell(new Cell()
                        .Add(new Paragraph(value).SetFont(fontBold).SetFontSize(8).SetFontColor(navy))
                        .SetBorder(Border.NO_BORDER)
                        .SetTextAlignment(TextAlignment.RIGHT)
                        .SetPaddingBottom(3));
                }

                AddInfoRow("Receipt No.:", referenceNo);
                AddInfoRow("Date:", DateTime.Now.ToString("MMMM dd, yyyy"));
                AddInfoRow("Time:", DateTime.Now.ToString("hh:mm tt"));
                AddInfoRow("Customer:", customerName);
                AddInfoRow("Payment Method:", "Counter / Cash");

                doc.Add(infoTable);

                // ── Thin Line ─────────────────────────────────────────────────
                Table thinLine = new Table(UnitValue.CreatePercentArray(new float[] { 1 }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(8);
                thinLine.AddCell(new Cell()
                    .SetBackgroundColor(lineGray)
                    .SetHeight(1)
                    .SetBorder(Border.NO_BORDER));
                doc.Add(thinLine);

                // ── Items Table Header ────────────────────────────────────────
                Table itemsTable = new Table(UnitValue.CreatePercentArray(new float[] { 3.5f, 1f, 1.5f, 1.5f }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(0);

                string[] headers = { "PRODUCT", "QTY", "UNIT PRICE", "TOTAL" };
                TextAlignment[] headerAligns = {
                    TextAlignment.LEFT,
                    TextAlignment.CENTER,
                    TextAlignment.RIGHT,
                    TextAlignment.RIGHT
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    itemsTable.AddCell(new Cell()
                        .Add(new Paragraph(headers[i]).SetFont(fontBold).SetFontSize(9).SetFontColor(white))
                        .SetBackgroundColor(navy)
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(7)
                        .SetTextAlignment(headerAligns[i]));
                }

                // ── Items Table Row ───────────────────────────────────────────
                string[] values = {
                    productName,
                    quantity.ToString(),
                    $"P{unitPrice:N2}",
                    $"P{totalAmount:N2}"
                };

                TextAlignment[] rowAligns = {
                    TextAlignment.LEFT,
                    TextAlignment.CENTER,
                    TextAlignment.RIGHT,
                    TextAlignment.RIGHT
                };

                for (int i = 0; i < values.Length; i++)
                {
                    itemsTable.AddCell(new Cell()
                        .Add(new Paragraph(values[i]).SetFont(fontRegular).SetFontSize(9).SetFontColor(darkText))
                        .SetBackgroundColor(lightBlue)
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(7)
                        .SetTextAlignment(rowAligns[i]));
                }

                doc.Add(itemsTable);

                // ── Totals ────────────────────────────────────────────────────
                decimal tax = totalAmount * 0.12m;
                decimal subtotal = totalAmount - tax;

                Table totalsTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .SetWidth(UnitValue.CreatePercentValue(55))
                    .SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.RIGHT)
                    .SetMarginTop(10)
                    .SetMarginBottom(14);

                void AddTotalRow(string label, string value, bool bold = false)
                {
                    PdfFont f = bold ? fontBold : fontRegular;
                    float size = bold ? 10f : 9f;

                    totalsTable.AddCell(new Cell()
                        .Add(new Paragraph(label).SetFont(f).SetFontSize(size).SetFontColor(bold ? navy : darkText))
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(3));

                    totalsTable.AddCell(new Cell()
                        .Add(new Paragraph(value).SetFont(f).SetFontSize(size).SetFontColor(bold ? navy : darkText))
                        .SetBorder(Border.NO_BORDER)
                        .SetTextAlignment(TextAlignment.RIGHT)
                        .SetPadding(3));
                }

                AddTotalRow("Subtotal (excl. VAT):", $"P{subtotal:N2}");
                AddTotalRow("VAT (12%):", $"P{tax:N2}");

                // Bold total row with top border
                SolidBorder topBorder = new SolidBorder(navy, 1);

                totalsTable.AddCell(new Cell()
                    .Add(new Paragraph("TOTAL AMOUNT:").SetFont(fontBold).SetFontSize(12).SetFontColor(navy))
                    .SetBorderTop(topBorder)
                    .SetBorderBottom(Border.NO_BORDER)
                    .SetBorderLeft(Border.NO_BORDER)
                    .SetBorderRight(Border.NO_BORDER)
                    .SetPadding(5));

                totalsTable.AddCell(new Cell()
                    .Add(new Paragraph($"P{totalAmount:N2}").SetFont(fontBold).SetFontSize(12).SetFontColor(navy))
                    .SetBorderTop(topBorder)
                    .SetBorderBottom(Border.NO_BORDER)
                    .SetBorderLeft(Border.NO_BORDER)
                    .SetBorderRight(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetPadding(5));

                doc.Add(totalsTable);

                // ── Bottom Divider ────────────────────────────────────────────
                doc.Add(divider);

                // ── Footer ────────────────────────────────────────────────────
                string[] footerLines =
                {
                    "Thank you for choosing Visionary Eye Clinic!",
                    "This receipt is your proof of purchase. Please keep it for your records.",
                    "For concerns, contact us at (033) 123-4567 or eyeclinic@email.com",
                    "Operating Hours: Mon-Sat  8:00 AM - 5:00 PM"
                };

                foreach (string line in footerLines)
                {
                    doc.Add(new Paragraph(line)
                        .SetFont(fontItalic).SetFontSize(8)
                        .SetFontColor(gray)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetMarginBottom(2));
                }

                doc.Close();
            }

            // ── Open PDF ──────────────────────────────────────────────────────
            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });

            System.Windows.Forms.MessageBox.Show(
                $"Receipt saved to your Desktop\nFolder: Eye Clinic Receipts\nFile: {fileName}",
                "Receipt Generated",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information);
        }
    }
}