using Aprillz.MewUI;

namespace FileMew;

internal sealed class Program
{
    public static void Main(string[] args)
    {
        // 设置默认图形后端，优先使用 Direct2D (Windows)
        Application.DefaultGraphicsBackend = OperatingSystem.IsWindows()
            ? GraphicsBackend.Direct2D
            : GraphicsBackend.OpenGL;

        var app = new FileMewApp();
        app.Run();
    }
}
