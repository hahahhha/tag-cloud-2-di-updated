using Autofac;
using FractalPainting.Abstractions;
using FractalPainting.Infrastructure;
using FractalPainting.Infrastructure.FileReaders;

namespace FractalPainting;

public class AppModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<TxtFileReader>()
            .SingleInstance();
        builder.RegisterType<DocFileReader>()
            .SingleInstance();
        builder.RegisterType<DocxFileReader>()
            .SingleInstance();

        builder.RegisterType<BoringWordProvider>()
            .As<IBoringWordProvider>()
            .SingleInstance();
        
        builder.RegisterType<FileTextProcessor>()
            .SingleInstance();
    }
}