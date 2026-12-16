using System.Drawing;
using Autofac;
using FractalPainting.Abstractions;
using FractalPainting.Domain.Layout;
using FractalPainting.Infrastructure;
using FractalPainting.Infrastructure.FileReaders;

namespace FractalPainting;

public class AppModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<ArchimedeanSpiral>()
            .As<ICenterPointProvider>()
            .WithParameter("center", new Point(800, 500));

        builder.RegisterType<CircularCloudLayouter>()
            .As<ICloudLayouter>();

        builder.RegisterType<TxtFileReader>()
            .As<IFileReader>()
            .SingleInstance();
        builder.RegisterType<DocFileReader>()
            .SingleInstance();
        builder.RegisterType<DocxFileReader>()
            .SingleInstance();

        builder.RegisterType<BoringWordProvider>()
            .As<IBoringWordProvider>()
            .SingleInstance();
        builder.RegisterType<WordStatisticsProvider>()
            .As<IWordStatisticsProvider>()
            .SingleInstance();

        builder.RegisterType<FileTextProcessor>()
            .SingleInstance();

        builder.RegisterType<WordCloudRenderer>();
        builder.RegisterType<WordCloudDataProvider>();
        builder.RegisterType<WordCloudGenerator>();
    }
}