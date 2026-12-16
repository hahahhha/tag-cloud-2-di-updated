using System.Drawing;
using Autofac;
using FractalPainting.Domain.Layout;
using FractalPainting.Infrastructure;

namespace FractalPainting;

public static class Program
{
    private static readonly WordCloudDrawingConfig Config = new WordCloudDrawingConfig(
        20, 100, new Size(1800, 1800), 20, 20, Color.Black, Color.Wheat, "Arial");
    public static void Main(string[] args)
    {
        const string fileName = "input.txt";
        var filesDirectory = Path.Combine(
            AppContext.BaseDirectory,
            "TestData"
        );
        var filePath = Path.Combine(filesDirectory, fileName);
        var builder = new ContainerBuilder();
        builder.RegisterModule<AppModule>();
        using var container = builder.Build();
        
        var generator = container.Resolve<WordCloudGenerator>();
        generator.DrawInFile(filePath, "image.png", Config);
    }
}