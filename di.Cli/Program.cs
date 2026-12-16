using System.Drawing;
using Autofac;
using CommandLine;
using FractalPainting;
using FractalPainting.Infrastructure;

namespace di.Cli;

public static class Program
{
    public static void Main(string[] args)
    {
        var options = ParseArguments(args);

        if (options is null)
            return;

        var config = new WordCloudDrawingConfig(
            options.MinWordSizePt,
            options.MaxWordSizePt,
            new Size(options.Width, options.Height),
            ColorTranslator.FromHtml(options.FontColor),
            ColorTranslator.FromHtml(options.BackgroundColor),
            options.FontFamily,
            options.Spacing);

        var builder = new ContainerBuilder();
        builder.RegisterModule<AppModule>();

        using var container = builder.Build();

        var generator = container.Resolve<WordCloudGenerator>();
        
        generator.DrawInFile(
            options.InputPath,
            options.OutputPath,
            config);
    }

    private static CommandLineOptions? ParseArguments(string[] args)
    {
        return Parser.Default
            .ParseArguments<CommandLineOptions>(args)
            .MapResult(
                options => options,
                errors => (CommandLineOptions?)null);
    }
}