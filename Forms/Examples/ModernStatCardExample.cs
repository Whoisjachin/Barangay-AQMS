using BrgyAQMS.Helpers;

namespace BrgyAQMS.Forms.Examples;

/// <summary>
/// Example: How to Use ModernStatCard Control Programmatically
/// 
/// This example demonstrates:
/// - Creating a ModernStatCard
/// - Adding Title, Value, and Icon PictureBox
/// - Proper alignment and styling
/// </summary>
public static class ModernStatCardExample
{
    /// <summary>
    /// Creates a fully configured stat card with title, value, and icon.
    /// 
    /// Example usage:
    /// var card = ModernStatCardExample.CreateStatCard(
    ///     title: "Total Residents",
    ///     value: "1,240",
    ///     icon: Resources.users_teal,
    ///     cardSize: new Size(300, 120)
    /// );
    /// panel.Controls.Add(card);
    /// </summary>
    public static ModernStatCard CreateStatCard(
        string title,
        string value,
        Image? icon = null,
        Size? cardSize = null,
        Color? cardColor = null,
        int borderRadius = 16)
    {
        // Default card size if not specified
        var size = cardSize ?? new Size(300, 120);

        // Create the card
        var card = new ModernStatCard
        {
            Size = size,
            CardBackColor = cardColor ?? Color.White,
            BorderRadius = borderRadius,
            ShowShadow = true,
            Margin = new Padding(10),
        };

        // Add PictureBox for icon (left side)
        var picIcon = new PictureBox
        {
            Image = icon,
            Size = new Size(56, 56),
            Location = new Point(16, (size.Height - 56) / 2),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Cursor = Cursors.Default,
            Anchor = AnchorStyles.Left | AnchorStyles.Top
        };
        card.Controls.Add(picIcon);

        // Calculate position for text (right side of icon)
        var textStartX = picIcon.Right + 16;
        var textWidth = size.Width - textStartX - 12;

        // Add Title Label (top-right)
        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = BrgyAQMS.Forms.UiTheme.PrimaryBlue,
            Location = new Point(textStartX, 12),
            Size = new Size(textWidth, 28),
            AutoSize = false,
            TextAlign = ContentAlignment.TopLeft,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        card.Controls.Add(lblTitle);

        // Add Value Label (bottom-right)
        var lblValue = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 20f, FontStyle.Bold),
            ForeColor = Color.FromArgb(52, 58, 64),
            Location = new Point(textStartX, 42),
            Size = new Size(textWidth, 48),
            AutoSize = false,
            TextAlign = ContentAlignment.TopLeft,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        card.Controls.Add(lblValue);

        return card;
    }

    /// <summary>
    /// Creates multiple stat cards in a flow layout.
    /// 
    /// Example usage:
    /// var cards = ModernStatCardExample.CreateStatCardGrid(new[]
    /// {
    ///     ("Total Residents", "1,240", Resources.users_teal),
    ///     ("Pending Appointments", "42", Resources.calendar_plus_gold),
    ///     ("Active Queues", "8", Resources.server_bluegray)
    /// });
    /// foreach (var card in cards)
    ///     flowLayout.Controls.Add(card);
    /// </summary>
    public static List<ModernStatCard> CreateStatCardGrid(
        (string title, string value, Image? icon)[] cardSpecs)
    {
        var cards = new List<ModernStatCard>();

        foreach (var (title, value, icon) in cardSpecs)
        {
            var card = CreateStatCard(title, value, icon);
            cards.Add(card);
        }

        return cards;
    }

    /// <summary>
    /// Advanced: Creates a card with custom colors and styling.
    /// 
    /// Example usage:
    /// var card = ModernStatCardExample.CreateStyledStatCard(
    ///     title: "Revenue",
    ///     value: "₱45,000",
    ///     icon: Resources.wallet_green,
    ///     backgroundColor: Color.FromArgb(245, 255, 250),  // Light green tint
    ///     titleColor: Color.FromArgb(0, 100, 50),
    ///     valueColor: Color.FromArgb(0, 150, 80),
    ///     borderRadius: 20
    /// );
    /// </summary>
    public static ModernStatCard CreateStyledStatCard(
        string title,
        string value,
        Image? icon = null,
        Color? backgroundColor = null,
        Color? titleColor = null,
        Color? valueColor = null,
        int borderRadius = 16)
    {
        var card = CreateStatCard(title, value, icon, borderRadius: borderRadius);

        if (backgroundColor.HasValue)
        {
            card.CardBackColor = backgroundColor.Value;
        }

        // Find and update label colors
        var titleLabel = card.Controls.OfType<Label>().FirstOrDefault(l => l.Text == title);
        var valueLabel = card.Controls.OfType<Label>().FirstOrDefault(l => l.Text == value);

        if (titleLabel != null && titleColor.HasValue)
        {
            titleLabel.ForeColor = titleColor.Value;
        }

        if (valueLabel != null && valueColor.HasValue)
        {
            valueLabel.ForeColor = valueColor.Value;
        }

        return card;
    }
}

/// <summary>
/// EXAMPLE: How to integrate ModernStatCard into AdminDashboardPanel.
/// 
/// Replace the existing stat card creation logic with:
/// 
/// private void InitializeModernStatCards()
/// {
///     var cardSpecs = new (string, string, Image?)[]
///     {
///         ("Total Residents", "1,240", BrgyAQMS.Properties.Resources.users_teal),
///         ("Pending Appointments", "42", BrgyAQMS.Properties.Resources.calendar_plus_gold),
///         ("Active Queues", "8", BrgyAQMS.Properties.Resources.server_bluegray),
///         ("Total Transactions", "523", BrgyAQMS.Properties.Resources.history_purple),
///         ("Released Today", "18", BrgyAQMS.Properties.Resources.wallet_green)
///     };
///
///     foreach (var (title, value, icon) in cardSpecs)
///     {
///         var card = ModernStatCardExample.CreateStatCard(title, value, icon);
///         flowLayoutPanelCards.Controls.Add(card);
///     }
/// }
/// 
/// ALTERNATIVE: Create a factory method in AdminDashboardPanel
/// 
/// private ModernStatCard CreateStatCard(string title, string value, Image? icon)
/// {
///     return ModernStatCardExample.CreateStatCard(
///         title: title,
///         value: value,
///         icon: icon,
///         cardSize: new Size(280, 110),
///         cardColor: Color.White,
///         borderRadius: 16
///     );
/// }
/// </summary>
