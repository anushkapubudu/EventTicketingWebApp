using QRCoder;

namespace EventTicketingWebApp.Helpers
{
    public static class QrCodeHelper
    {
        public static byte[] GenerateQrCode(string ticketData, int size = 200)
        {
            try
            {
                using var qrGenerator = new QRCodeGenerator();
                using var qrCodeData = qrGenerator.CreateQrCode(ticketData, QRCodeGenerator.ECCLevel.Q);
                using var qrCode = new PngByteQRCode(qrCodeData);
                return qrCode.GetGraphic(size);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating QR code: {ex.Message}", ex);
            }
        }

        public static string GenerateTicketData(Guid ticketId, string eventTitle, DateTime eventDate, string ticketType, string customerName)
        {
            return $"TICKET:{ticketId}|EVENT:{eventTitle}|DATE:{eventDate:yyyy-MM-dd HH:mm}|TYPE:{ticketType}|CUSTOMER:{customerName}|VALIDATED:false";
        }
    }
}