using System.Text;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        var publishedWebRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            WebRootPath = Directory.Exists(publishedWebRoot) ? publishedWebRoot : null
        });

        ValidateJwtKey(builder.Configuration);
        ConfigureServices(builder);

        var app = builder.Build();

        ConfigurePipeline(app);
        await InitializeAsync(app, builder.Configuration);

        app.Run();
    }

    private static void ValidateJwtKey(IConfiguration configuration)
    {
        var jwtKey = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Configure Jwt:Key before starting the API.");
        if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
            throw new InvalidOperationException("Jwt:Key must be at least 32 bytes.");
    }
}
