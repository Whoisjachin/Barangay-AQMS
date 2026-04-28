using BrgyAQMS.Forms;

namespace BrgyAQMS.Helpers;

public static class ToastHelper
{
    public static void Success(string message)
    {
        ToastNotification.Show(message, ToastType.Success);
    }

    public static void Error(string message)
    {
        ToastNotification.Show(message, ToastType.Error);
    }

    public static void Warning(string message)
    {
        ToastNotification.Show(message, ToastType.Warning);
    }
}
