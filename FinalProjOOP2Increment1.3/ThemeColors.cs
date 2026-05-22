using System.Drawing;

namespace FinalProjOOP2Increment1._3
{
    /// <summary>
    /// Centralized color scheme for PropTrack application
    /// 3-Color Theme: Cream/Brown/Slate Blue
    /// </summary>
    public static class ThemeColors
    {
        // Main Colors
        public static readonly Color Background = Color.FromArgb(250, 247, 240);      // Cream
        public static readonly Color PrimaryButton = Color.FromArgb(123, 63, 0);        // Brown
        public static readonly Color SecondaryButton = Color.FromArgb(44, 62, 107);     // Slate Blue
        public static readonly Color BorderColor = Color.FromArgb(123, 63, 0);         // Brown
        
        // Text Colors
        public static readonly Color HeadingText = Color.FromArgb(123, 63, 0);         // Brown
        public static readonly Color LabelText = Color.FromArgb(44, 62, 107);          // Slate Blue
        public static readonly Color DarkGray = Color.FromArgb(64, 64, 64);           // Dark Gray
        public static readonly Color WhiteText = Color.White;                           // White
        
        // Status Colors (keep existing)
        public static readonly Color StatusAvailable = Color.FromArgb(40, 167, 69);     // Green
        public static readonly Color StatusSold = Color.FromArgb(220, 53, 69);         // Red
        public static readonly Color StatusPending = Color.FromArgb(255, 193, 7);      // Yellow
        
        // Additional colors for compatibility
        public static readonly Color PrimaryText = Color.White;           // White text for buttons
        public static readonly Color TertiaryButton = Color.FromArgb(108, 117, 125); // Gray for tertiary buttons
        public static readonly Color DangerButton = Color.FromArgb(220, 53, 69); // Red for danger buttons
        
        // UI Elements
        public static readonly Color PanelBackground = Color.FromArgb(255, 255, 255);   // White
        public static readonly Color GridLine = Color.FromArgb(200, 200, 200);        // Light Gray
        public static readonly Color HoverBackground = Color.FromArgb(245, 242, 235);  // Light Cream
    }

    /// <summary>
    /// Standardized button styles for consistent appearance
    /// </summary>
    public static class ButtonStyles
    {
        public static void ApplyPrimaryStyle(Button button)
        {
            button.BackColor = ThemeColors.PrimaryButton;
            button.ForeColor = ThemeColors.WhiteText;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        public static void ApplySecondaryStyle(Button button)
        {
            button.BackColor = ThemeColors.SecondaryButton;
            button.ForeColor = ThemeColors.WhiteText;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        public static void ApplyCancelStyle(Button button)
        {
            button.BackColor = Color.Transparent;
            button.ForeColor = ThemeColors.BorderColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = ThemeColors.BorderColor;
            button.Font = new Font("Segoe UI", 9.5f);
            button.Cursor = Cursors.Hand;
        }

        public static void ApplyNavigationStyle(Label label)
        {
            label.BackColor = Color.Transparent;
            label.ForeColor = ThemeColors.LabelText;
            label.Font = new Font("Segoe UI", 9.5f);
            label.Cursor = Cursors.Hand;
        }

        public static void ApplyActiveNavigationStyle(Label label)
        {
            label.BackColor = Color.Transparent;
            label.ForeColor = ThemeColors.HeadingText;
            label.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            label.Cursor = Cursors.Hand;
        }

        public static void ApplyHeadingStyle(Label label)
        {
            label.BackColor = Color.Transparent;
            label.ForeColor = ThemeColors.HeadingText;
            label.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
        }

        public static void ApplyLabelStyle(Label label)
        {
            label.BackColor = Color.Transparent;
            label.ForeColor = ThemeColors.LabelText;
            label.Font = new Font("Segoe UI", 9.5f);
        }

        public static void ApplyTitleStyle(Label label)
        {
            label.BackColor = Color.Transparent;
            label.ForeColor = ThemeColors.HeadingText;
            label.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        }
    }
}
