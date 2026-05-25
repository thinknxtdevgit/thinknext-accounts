using AspNetCore.Reporting;

namespace ThinknextSoft.Models
{
    public class LocalReportWrapper : IDisposable
    {
        public LocalReport Report { get; }

        public LocalReportWrapper(string reportPath)
        {
            Report = new LocalReport(reportPath);
        }

        // IDisposable interface के लिए method
        public void Dispose()
        {
            // फिलहाल LocalReport में dispose method नहीं है,
            // इसलिए यहाँ cleanup code की जरूरत नहीं।
            // अगर कभी future में जरूरी हुआ तो यहाँ लिखेंगे।
        }
    }
}