# BrgyAQMS Copilot Instructions

## Project
C# WinForms, .NET 9, MySQL backend (Increment 1 uses MockData).
Author: RV Jachin P. Canoy. Covers 19 barangays of Minglanilla, Cebu.

## Architecture rules
- Models live in BrgyAQMS/Models/
- Forms live in BrgyAQMS/Forms/
- Enums live in BrgyAQMS/Enums/
- Services (ReceiptService, etc.) live in BrgyAQMS/Services/
- Always use DatabaseManager.Instance for data access
- Use ToastNotification.Show() for user feedback, never MessageBox for success/info
- Use ButtonStyler.Primary(), ButtonStyler.Danger() for button styling
- Use FormStyler.ApplyContentForm(this) in every new Form constructor

## Payment
- PaymentMode enum: Cash, GCash, Maya, OnlineBanking, Other
- Transaction model has PaymentMode and ReferenceNumber properties
- GCash QR uses QRCoder package
- PDF receipts use QuestPDF (Community license)

## Key packages
- QuestPDF 2026.2.4 — PDF generation
- QRCoder 1.8.0 — QR codes
- Guna.UI2.WinForms — styled controls
- MySql.Data — database
- LiveChartsCore — charts in ReportsForm