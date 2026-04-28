namespace BrgyAQMS.Helpers;

public static class ResourceLoader
{
    private static string ResPath => System.IO.Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "Resources");

    public static Image Load(string filename)
    {
        try
        {
            string path = System.IO.Path.Combine(ResPath, filename);
            if (!System.IO.File.Exists(path)) return null;
            return new Bitmap(path);
        }
        catch
        {
            return null;
        }
    }

    public static Icon ToIcon(string filename)
    {
        try
        {
            var bmp = new Bitmap(System.IO.Path.Combine(ResPath, filename));
            var thumb = new Bitmap(bmp, 32, 32);
            return Icon.FromHandle(thumb.GetHicon());
        }
        catch
        {
            return null;
        }
    }

    public static Image Scale(string filename, int w, int h)
    {
        try
        {
            string path = System.IO.Path.Combine(ResPath, filename);
            if (!System.IO.File.Exists(path)) return null;
            var original = new Bitmap(path);
            return new Bitmap(original, w, h);
        }
        catch
        {
            return null;
        }
    }
}
