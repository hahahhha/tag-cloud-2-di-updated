using System.Drawing;
using Autofac;
using FractalPainting.Abstractions;
using FractalPainting.Domain.Layout;
using FractalPainting.Infrastructure;
using FractalPainting.Infrastructure.FileReaders;
using FractalPainting.Infrastructure.WordTransformers;

namespace di.Cli;

public class AppModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register((context, parameters) =>
            {
                var center = parameters.TypedAs<Point>();

                var provider = context.Resolve<ICenterPointProvider>(
                    TypedParameter.From(center));

                return new CircularCloudLayouter(provider);
            })
            .As<ICloudLayouter>()
            .InstancePerDependency();

        builder.RegisterType<CircularCloudLayouter>()
            .As<ICloudLayouter>();

        builder.RegisterType<TxtFileReader>()
            .As<IFileReader>()
            .SingleInstance();
        builder.RegisterType<DocFileReader>()
            .SingleInstance();
        builder.RegisterType<DocxFileReader>()
            .SingleInstance();

        builder.RegisterType<FixedBoringWordProvider>()
            .As<IWordFilter>()
            .SingleInstance();

        builder.RegisterType<LowerCaseTransformer>()
            .As<IWordTransformer>()
            .SingleInstance();
        
        builder.RegisterType<WordStatisticsProvider>()
            .As<IWordStatisticsProvider>()
            .SingleInstance();

        builder.RegisterType<FileTextProcessor>();

        builder.RegisterType<WordCloudRenderer>();
        builder.RegisterType<WordCloudDataProvider>();
        builder.RegisterType<WordCloudGenerator>();
    }
}