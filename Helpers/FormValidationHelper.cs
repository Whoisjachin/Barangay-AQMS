using System.Drawing;
using System.Threading.Tasks;

namespace BrgyAQMS.Helpers;

public static class FormValidationHelper
{
    public static Label ShowFieldError(Control field, string message)
    {
        try
        {
            var parent = field.Parent ?? field;
            // Remove existing error label if present
            var existing = parent.Controls.Find(field.Name + "_err", false).FirstOrDefault() as Label;
            if (existing != null)
            {
                existing.Text = message;
                existing.Visible = true;
                return existing;
            }

            var lbl = new Label()
            {
                Name = field.Name + "_err",
                AutoSize = true,
                ForeColor = Color.FromArgb(192, 0, 0),
                Font = new Font("Segoe UI", 8f, FontStyle.Regular),
                Text = message
            };

            // Position to the right of the field if space; otherwise below
            try
            {
                var x = field.Right + 8;
                var y = field.Top + Math.Max(0, (field.Height - lbl.PreferredHeight) / 2);
                lbl.Location = new Point(x, y);
            }
            catch
            {
                lbl.Location = new Point(field.Left, field.Bottom + 4);
            }

            parent.Controls.Add(lbl);
            lbl.BringToFront();
            return lbl;
        }
        catch
        {
            return null!;
        }
    }

    public static void ClearFieldError(Control field)
    {
        try
        {
            var parent = field.Parent ?? field;
            var existing = parent.Controls.Find(field.Name + "_err", false).FirstOrDefault() as Label;
            if (existing != null)
            {
                parent.Controls.Remove(existing);
                existing.Dispose();
            }
        }
        catch { }
    }

    public static async Task ShakeAsync(Control control, int amplitude = 8, int cycles = 10, int delayMs = 20)
    {
        if (control == null || control.IsDisposed) return;

        // Try to use Guna2AnimateWindow for a native shake if available (reflection to avoid compile-time dependency)
        try
        {
            var gunaType = Type.GetType("Guna.UI2.WinForms.Guna2AnimateWindow, Guna.UI2.WinForms");
            if (gunaType != null)
            {
                var instance = Activator.CreateInstance(gunaType);
                if (instance != null)
                {
                    // Set target control if property exists
                    var targetProp = gunaType.GetProperty("TargetControl");
                    if (targetProp != null && targetProp.CanWrite)
                    {
                        targetProp.SetValue(instance, control);
                    }

                    // Optionally set animation type to a wind/shake-like effect if available
                    var animProp = gunaType.GetProperty("AnimationType");
                    if (animProp != null && animProp.CanWrite)
                    {
                        try
                        {
                            // Attempt to set enum value if present; fall back if not
                            var enumType = animProp.PropertyType;
                            var parse = Enum.GetValues(enumType).Cast<object>().FirstOrDefault();
                            if (parse != null)
                                animProp.SetValue(instance, parse);
                        }
                        catch { }
                    }

                    // Try invoking a method to start animation (common names)
                    var method = gunaType.GetMethod("Animate") ?? gunaType.GetMethod("AnimateWindow") ?? gunaType.GetMethod("Show");
                    if (method != null)
                    {
                        method.Invoke(instance, null);
                        return;
                    }
                }
            }
        }
        catch
        {
            // ignore and fall back to manual animation
        }

        // Fallback manual shake if Guna component is not available
        var original = control.Location;
        for (int i = 0; i < cycles; i++)
        {
            try { control.Location = new Point(original.X + amplitude, original.Y); } catch { }
            await Task.Delay(delayMs);
            try { control.Location = new Point(original.X - amplitude, original.Y); } catch { }
            await Task.Delay(delayMs);
        }

        try { control.Location = original; } catch { }
    }
}
