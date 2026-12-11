using Autofac;

namespace FractalPainting;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<AppModule>();
        using var container = builder.Build();
    }
}