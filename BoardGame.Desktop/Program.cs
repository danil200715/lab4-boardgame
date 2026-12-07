using Avalonia;
using Avalonia.Media;

namespace BoardGame.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        AppBuilder.Configure<App>().UsePlatformDetect()
            .With(new FontManagerOptions { DefaultFamilyName = App.BundledFont })
            .StartWithClassicDesktopLifetime(args);
    }
}
