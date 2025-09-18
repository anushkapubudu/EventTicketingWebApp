using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Drawing;
using System.Drawing.Imaging;

namespace EventTicketingWebApp.Helpers
{
    public static class PdfHelper
    {
        /// <summary>
        /// Generates a PDF document containing ticket information and QR code
        /// </summary>
        /// <param name="ticketData">The ticket data</param>
        /// <param name="qrCodeBytes">The QR code image as byte array</param>
        /// <returns>PDF document as byte array</returns>
        public static byte[] GenerateTicketPdf(TicketPdfData ticketData, byte[] qrCodeBytes)
        {
            try
            {
                using var memoryStream = new MemoryStream();
                var document = new Document(PageSize.A4, 20, 20, 20, 20);
                var writer = PdfWriter.GetInstance(document, memoryStream);
                
                document.Open();

                // Add title
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.DARK_GRAY);
                var title = new Paragraph("EVENT TICKET", titleFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20
                };
                document.Add(title);

                // Create table for layout
                var table = new PdfPTable(2)
                {
                    WidthPercentage = 100,
                    SpacingAfter = 20
                };

                // Set column widths (60% for details, 40% for QR code)
                table.SetWidths(new float[] { 3.5f, 2.5f });

                // Left column - Ticket Details
                var detailsCell = new PdfPCell();
                detailsCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                detailsCell.Padding = 10;

                var detailsContent = new Paragraph();
                
                // Event details
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.DARK_GRAY);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);
                
                detailsContent.Add(new Paragraph("Event Details", headerFont) { SpacingAfter = 10 });
                detailsContent.Add(new Paragraph($"Event: {ticketData.EventTitle}", normalFont) { SpacingAfter = 5 });
                detailsContent.Add(new Paragraph($"Date: {ticketData.EventDate:dddd, MMMM dd, yyyy}", normalFont) { SpacingAfter = 5 });
                detailsContent.Add(new Paragraph($"Time: {ticketData.EventDate:HH:mm}", normalFont) { SpacingAfter = 5 });
                detailsContent.Add(new Paragraph($"Venue: {ticketData.Venue}", normalFont) { SpacingAfter = 5 });
                detailsContent.Add(new Paragraph($"Ticket Type: {ticketData.TicketType}", normalFont) { SpacingAfter = 5 });
                detailsContent.Add(new Paragraph($"Price: Rs. {ticketData.Price:N2}", normalFont) { SpacingAfter = 15 });

                // Customer details
                detailsContent.Add(new Paragraph("Customer Details", headerFont) { SpacingAfter = 10 });
                detailsContent.Add(new Paragraph($"Name: {ticketData.CustomerName}", normalFont) { SpacingAfter = 5 });
                detailsContent.Add(new Paragraph($"Email: {ticketData.CustomerEmail}", normalFont) { SpacingAfter = 5 });
                detailsContent.Add(new Paragraph($"Phone: {ticketData.CustomerPhone}", normalFont) { SpacingAfter = 15 });

                // Ticket details
                detailsContent.Add(new Paragraph("Ticket Information", headerFont) { SpacingAfter = 10 });
                detailsContent.Add(new Paragraph($"Ticket ID: {ticketData.TicketId}", normalFont) { SpacingAfter = 5 });
                detailsContent.Add(new Paragraph($"Booking ID: {ticketData.BookingId}", normalFont) { SpacingAfter = 5 });
                detailsContent.Add(new Paragraph($"Purchase Date: {ticketData.PurchaseDate:dddd, MMMM dd, yyyy}", normalFont) { SpacingAfter = 5 });

                detailsCell.AddElement(detailsContent);
                table.AddCell(detailsCell);

                // Right column - QR Code
                var qrCell = new PdfPCell();
                qrCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                qrCell.HorizontalAlignment = Element.ALIGN_CENTER;
                qrCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                qrCell.Padding = 10;

                // Add QR code image
                var qrImage = iTextSharp.text.Image.GetInstance(qrCodeBytes);
                qrImage.ScaleToFit(150, 150);
                qrCell.AddElement(qrImage);

                // Add QR code label
                var qrLabel = new Paragraph("Scan for verification", normalFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingBefore = 10
                };
                qrCell.AddElement(qrLabel);

                table.AddCell(qrCell);
                document.Add(table);

                // Add footer
                var footerFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, BaseColor.GRAY);
                var footer = new Paragraph("This ticket is valid for entry to the event. Please keep this ticket safe.", footerFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingBefore = 30
                };
                document.Add(footer);

                document.Close();
                return memoryStream.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating PDF: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// Data class for PDF generation
    /// </summary>
    public class TicketPdfData
    {
        public Guid TicketId { get; set; }
        public Guid BookingId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Venue { get; set; } = string.Empty;
        public string TicketType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
    }
}
