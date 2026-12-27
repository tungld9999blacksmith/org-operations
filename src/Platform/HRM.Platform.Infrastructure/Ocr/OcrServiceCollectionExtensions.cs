using HRM.Platform.Abstractions.Ocr;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HRM.Platform.Infrastructure.Ocr;

public static class OcrServiceCollectionExtensions
{
    /// <summary>Selects IDocumentOcr by Ocr:Provider. Modules inject only the port.</summary>
    public static IServiceCollection AddHrmOcr(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var provider = configuration.GetSection(OcrOptions.SectionName).Get<OcrOptions>()?.Provider ?? OcrProvider.None;

        // Invented values must never reach real personnel files.
        if (provider == OcrProvider.Fake && environment.IsProduction())
        {
            throw new InvalidOperationException("Ocr:Provider = Fake is not allowed in Production. Set None or configure a real OCR engine.");
        }

        return provider == OcrProvider.Fake
            ? services.AddSingleton<IDocumentOcr, FakeDocumentOcr>()
            : services.AddSingleton<IDocumentOcr, UnavailableDocumentOcr>();
    }
}
