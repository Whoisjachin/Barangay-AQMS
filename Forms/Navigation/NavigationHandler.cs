using Guna.UI2.WinForms;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BrgyAQMS.Forms.Navigation;

/// <summary>
/// Manages navigation button states with tri-color icon logic:
/// - DEFAULT: Gray text, white icon, transparent background
/// - HOVER: Teal text (#2DD4BF), teal icon, dark background (#161E2E)
/// - ACTIVE: Navy text (#1B263B), gold icon, white background with left border radius
/// </summary>
public class NavigationHandler
{
    private readonly Dictionary<Guna2Button, NavigationItem> _navigationMap = new();
    private Guna2Button? _activeButton;
    private Label? _pageTitle;

    public NavigationHandler(Label? pageTitleLabel = null)
    {
        _pageTitle = pageTitleLabel;
    }

    /// <summary>
    /// Register a navigation button with its icon variants and display name.
    /// </summary>
    public void RegisterButton(Guna2Button button, string displayName, Image defaultIcon, Image hoverIcon, Image activeIcon)
    {
        var item = new NavigationItem
        {
            Button = button,
            DisplayName = displayName,
            DefaultIcon = defaultIcon,
            HoverIcon = hoverIcon,
            ActiveIcon = activeIcon
        };

        _navigationMap[button] = item;

        // Wire up events
        button.MouseEnter += (s, e) => OnButtonHoverEnter(button);
        button.MouseLeave += (s, e) => OnButtonHoverLeave(button);
        button.Click += (s, e) => SetActiveButton(button);

        // Set initial state
        ApplyDefaultState(button);
    }

    /// <summary>
    /// Set a button as the active navigation item.
    /// </summary>
    public void SetActiveButton(Guna2Button button)
    {
        if (!_navigationMap.ContainsKey(button))
            return;

        // Deactivate previous button
        if (_activeButton != null && _activeButton != button)
        {
            ApplyDefaultState(_activeButton);
        }

        // Activate new button
        ApplyActiveState(button);
        _activeButton = button;

        // Update page title if provided
        if (_pageTitle != null)
        {
            var item = _navigationMap[button];
            _pageTitle.Text = item.DisplayName.ToUpper();
        }
    }

    /// <summary>
    /// Get the currently active button.
    /// </summary>
    public Guna2Button? GetActiveButton() => _activeButton;

    private void OnButtonHoverEnter(Guna2Button button)
    {
        if (_activeButton == button)
            return;

        ApplyHoverState(button);
    }

    private void OnButtonHoverLeave(Guna2Button button)
    {
        if (_activeButton == button)
            return;

        ApplyDefaultState(button);
    }

    private void ApplyDefaultState(Guna2Button button)
    {
        if (!_navigationMap.TryGetValue(button, out var item))
            return;

        button.ForeColor = Color.Gray;
        button.FillColor = Color.Transparent;
        button.Image = item.DefaultIcon;
        button.ImageAlign = HorizontalAlignment.Left;
    }

    private void ApplyHoverState(Guna2Button button)
    {
        if (!_navigationMap.TryGetValue(button, out var item))
            return;

        button.ForeColor = ColorTranslator.FromHtml("#2DD4BF"); // Teal
        button.FillColor = ColorTranslator.FromHtml("#161E2E"); // Dark background
        button.Image = item.HoverIcon;
        button.ImageAlign = HorizontalAlignment.Left;
    }

    private void ApplyActiveState(Guna2Button button)
    {
        if (!_navigationMap.TryGetValue(button, out var item))
            return;

        button.ForeColor = Color.FromArgb(15, 23, 42); // Dark Navy Text
        button.FillColor = Color.White; // White background
        button.Image = item.ActiveIcon;
        button.ImageAlign = HorizontalAlignment.Left;
        button.BorderRadius = 12; // Rounded corners match your desired UI
    }

    /// <summary>
    /// Update all button icons (useful when theme or resources change).
    /// </summary>
    public void RefreshAllIcons()
    {
        foreach (var (button, item) in _navigationMap)
        {
            if (button == _activeButton)
            {
                button.Image = item.ActiveIcon;
            }
            else if (button.ClientRectangle.Contains(button.PointToClient(Cursor.Position)))
            {
                button.Image = item.HoverIcon;
            }
            else
            {
                button.Image = item.DefaultIcon;
            }
        }
    }

    /// <summary>
    /// Represents a navigation item with its associated button and icon variants.
    /// </summary>
    private class NavigationItem
    {
        public Guna2Button? Button { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public Image? DefaultIcon { get; set; }
        public Image? HoverIcon { get; set; }
        public Image? ActiveIcon { get; set; }
    }
}
