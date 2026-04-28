using BrgyAQMS.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BrgyAQMS.Services;

public static class ReceiptService
{
    public static byte[] GenerateReceipt(TransactionReportRow txn, string barangayName, string staffName)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var paymentMode = GetPaymentModeOrCash(txn);
        var referenceNo = $"BRGY-{txn.BarangayID:D3}-{txn.Date:yyyyMMdd}-{txn.TransactionID:D4}";

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(28);
                page.Size(PageSizes.A5);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Content().Column(column =>
                {
                    column.Spacing(8);

                    column.Item().AlignCenter().Text("Republic of the Philippines").SemiBold();
                    column.Item().AlignCenter().Text($"Barangay {barangayName}, Minglanilla, Cebu");

                    column.Item().PaddingTop(4).AlignCenter().Text("OFFICIAL RECEIPT").Bold().FontSize(14);

                    column.Item().PaddingVertical(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn(1);
                            cols.RelativeColumn(2);
                        });

                        AddDetailRow(table, "Reference No:", referenceNo);
                        AddDetailRow(table, "Date:", txn.Date.ToString("MMMM dd, yyyy hh:mm tt"));
                        AddDetailRow(table, "Resident:", txn.ResidentName);
                        AddDetailRow(table, "Service:", txn.ServiceName);
                        AddDetailRow(table, "Payment Method:", paymentMode);
                        AddDetailRow(table, "Amount Paid:", $"₱{txn.Amount:N2}");
                        AddDetailRow(table, "Processed by:", staffName);
                    });

                    column.Item().PaddingTop(10).AlignCenter().Element(ComposeSealPlaceholder);

                    column.Item().PaddingTop(8).AlignCenter().Text("This receipt is system-generated and valid without signature.")
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf();
    }

    private static void AddDetailRow(TableDescriptor table, string label, string value)
    {
        table.Cell().PaddingVertical(3).Text(label).SemiBold();
        table.Cell().PaddingVertical(3).Text(string.IsNullOrWhiteSpace(value) ? "-" : value);
    }

    private static string GetPaymentModeOrCash(TransactionReportRow txn)
    {
        var prop = txn.GetType().GetProperty("PaymentMode");
        var value = prop?.GetValue(txn)?.ToString();
        return string.IsNullOrWhiteSpace(value) ? "Cash" : value;
    }

    private static void ComposeSealPlaceholder(IContainer container)
    {
        var sealSvg = @"<svg width='72' height='72' xmlns='http://www.w3.org/2000/svg'>
  <circle cx='36' cy='36' r='30' stroke='#9AA6B2' stroke-width='2' fill='none' />
  <text x='36' y='40' text-anchor='middle' font-family='Arial' font-size='13' fill='#5A6B7D'>SEAL</text>
</svg>";

        container.Width(72).Height(72).Svg(sealSvg);
    }
}
