using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace TrelloDesktop;

public static class ModernUi
{
    private const int EmSetMargins = 0x00D3;
    private const int EcLeftMargin = 0x0001;
    private const int EcRightMargin = 0x0002;

    private const int DwmWindowCornerPreferenceAttribute = 33;
    private const int DwmWindowCornerPreferenceRound = 2;

    public static readonly Color WindowBackground = Color.FromArgb(243, 246, 252);
    public static readonly Color SurfaceBackground = Color.FromArgb(255, 255, 255);
    public static readonly Color SurfaceBorder = Color.FromArgb(214, 220, 235);
    public static readonly Color Primary = Color.FromArgb(0, 120, 212);
    public static readonly Color PrimaryHover = Color.FromArgb(16, 110, 190);
    public static readonly Color Secondary = Color.FromArgb(236, 240, 248);
    public static readonly Color SecondaryHover = Color.FromArgb(222, 230, 244);
    public static readonly Color Danger = Color.FromArgb(196, 43, 28);
    public static readonly Color DangerHover = Color.FromArgb(171, 37, 24);
    public static readonly Color TextPrimary = Color.FromArgb(27, 35, 56);
    public static readonly Color TextMuted = Color.FromArgb(56, 66, 88);

    public static void StyleForm(Form form)
    {
        form.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        form.BackColor = WindowBackground;
        form.ForeColor = TextPrimary;
    }

    public static void StylePrimaryButton(Button button) => StyleButton(button, Primary, PrimaryHover, Color.White, Color.Transparent);

    public static void StyleSecondaryButton(Button button) => StyleButton(button, Secondary, SecondaryHover, TextPrimary, SurfaceBorder);

    public static void StyleDangerButton(Button button) => StyleButton(button, Danger, DangerHover, Color.White, Color.Transparent);

    public static void StyleListBox(ListBox listBox)
    {
        listBox.BorderStyle = BorderStyle.FixedSingle;
        listBox.BackColor = SurfaceBackground;
        listBox.ForeColor = TextPrimary;
        listBox.Font = new Font("Segoe UI", 10.25F, FontStyle.Regular, GraphicsUnit.Point);
        listBox.IntegralHeight = false;
    }

    public static void StyleTextBox(TextBox textBox, bool multiline = false)
    {
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.BackColor = SurfaceBackground;
        textBox.ForeColor = TextPrimary;
        textBox.Font = new Font("Segoe UI", 10.25F, FontStyle.Regular, GraphicsUnit.Point);
        ApplyTextPadding(textBox, 5);
        if (!multiline)
        {
            textBox.Margin = new Padding(8, 6, 8, 6);
        }
    }

    public static void StyleComboBox(ComboBox comboBox)
    {
        comboBox.FlatStyle = FlatStyle.Flat;
        comboBox.BackColor = SurfaceBackground;
        comboBox.ForeColor = TextPrimary;
        comboBox.Font = new Font("Segoe UI", 10.25F, FontStyle.Regular, GraphicsUnit.Point);
    }

    public static void StyleCheckBox(CheckBox checkBox)
    {
        checkBox.ForeColor = TextPrimary;
        checkBox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
    }

    public static void StyleGroupBox(GroupBox groupBox)
    {
        groupBox.BackColor = SurfaceBackground;
        groupBox.ForeColor = TextPrimary;
        groupBox.Padding = new Padding(10);
    }

    public static void StyleStatusStrip(StatusStrip statusStrip, ToolStripStatusLabel label)
    {
        statusStrip.BackColor = SurfaceBackground;
        statusStrip.ForeColor = TextPrimary;
        statusStrip.Padding = new Padding(10, 0, 10, 0);
        label.ForeColor = TextPrimary;
        label.Margin = new Padding(6, 3, 6, 2);
    }

    public static void TryEnableRoundedWindow(Form form)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
        {
            return;
        }

        try
        {
            var preference = DwmWindowCornerPreferenceRound;
            _ = DwmSetWindowAttribute(form.Handle, DwmWindowCornerPreferenceAttribute, ref preference, Marshal.SizeOf<int>());
        }
        catch
        {
            // Rounded corners are best-effort styling and should never block app startup.
        }
    }

    public static void ApplyRoundedCorners(Control control, int radius)
    {
        void UpdateRegion()
        {
            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            control.Region?.Dispose();
            using var path = CreateRoundedRectanglePath(new Rectangle(0, 0, control.Width, control.Height), radius);
            control.Region = new Region(path);
        }

        control.SizeChanged += (_, _) => UpdateRegion();
        UpdateRegion();
    }

    private static void StyleButton(Button button, Color backColor, Color hoverColor, Color foreColor, Color borderColor)
    {
        var hasBorder = borderColor != Color.Transparent;

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = hasBorder ? 1 : 0;
        button.FlatAppearance.BorderColor = hasBorder ? borderColor : backColor;
        button.FlatAppearance.MouseDownBackColor = hoverColor;
        button.FlatAppearance.MouseOverBackColor = hoverColor;
        button.BackColor = backColor;
        button.ForeColor = foreColor;
        button.TextAlign = ContentAlignment.MiddleCenter;
        button.Padding = new Padding(12, 0, 12, 0);
        button.MinimumSize = new Size(0, 36);
        button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
        ApplyRoundedCorners(button, 8);

        button.MouseEnter += (_, _) =>
        {
            if (button.Enabled)
            {
                button.BackColor = hoverColor;
            }
        };

        button.MouseLeave += (_, _) =>
        {
            button.BackColor = backColor;
        };
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var diameter = radius * 2;
        var path = new GraphicsPath();

        path.StartFigure();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }

    private static void ApplyTextPadding(TextBox textBox, int padding)
    {
        void SetMargins()
        {
            if (!textBox.IsHandleCreated)
            {
                return;
            }

            var lParam = (padding << 16) | (padding & 0xFFFF);
            _ = SendMessage(textBox.Handle, EmSetMargins, (IntPtr)(EcLeftMargin | EcRightMargin), (IntPtr)lParam);
        }

        textBox.HandleCreated += (_, _) => SetMargins();
        SetMargins();
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
}
