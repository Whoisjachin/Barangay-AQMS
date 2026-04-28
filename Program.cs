using BrgyAQMS.Forms;
using System.IO;
using System.Configuration;
using BrgyAQMS.Data;

namespace BrgyAQMS;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            try { File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "startup_trace.txt"), "Main entered"); } catch { }

            Application.EnableVisualStyles();
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

            ApplicationConfiguration.Initialize();

            // Global UI exception handling to surface hidden startup errors
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => HandleException(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => HandleException(e.ExceptionObject as Exception);

            // Enable AntdUI animations for smooth transitions (best-effort)
            try
            {
                var configType = typeof(AntdUI.Config);
                var animationProp = configType.GetProperty("Animation");
                if (animationProp?.CanWrite == true && animationProp.PropertyType == typeof(bool))
                {
                    animationProp.SetValue(null, true);
                }
            }
            catch { }

            var splash = new BrgyAQMS.Forms.SplashScreen();
            splash.Show();
            splash.Refresh();

            System.Threading.Thread.Sleep(2800);

            splash.Close();

            try { File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "run_before.txt"), "starting"); } catch { }

            try
            {
                var cs = ConfigurationManager.ConnectionStrings["BrgyAQMS"]?.ConnectionString ?? "(null)";
                File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "cs.txt"), cs);
            }
            catch (Exception ex)
            {
                try { File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "cs_error.txt"), ex.ToString()); } catch { }
            }

            try
            {
                var ok = DatabaseManager.Instance.TryConnect();
                var msg = ok ? "ok" : (DatabaseManager.Instance.LastError ?? "failed");
                File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "dbconn.txt"), msg);
            }
            catch (Exception ex)
            {
                try { File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "dbconn_error.txt"), ex.ToString()); } catch { }
            }

            try
            {
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }
        catch (Exception ex)
        {
            HandleException(ex);
        }
    }

    private static void HandleException(Exception? ex)
    {
        try
        {
            var msg = ex?.ToString() ?? "Unknown error";
            try { MessageBox.Show(msg, "Unhandled exception", MessageBoxButtons.OK, MessageBoxIcon.Error); } catch { }
            try { File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "startup_error.txt"), msg); } catch { }
        }
        catch { }
    }
}
