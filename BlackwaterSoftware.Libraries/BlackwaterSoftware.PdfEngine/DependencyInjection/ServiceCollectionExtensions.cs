using BlackwaterSoftware.PdfEngine.Abstractions;
using BlackwaterSoftware.PdfEngine.Core;
using Microsoft.Extensions.DependencyInjection;

namespace BlackwaterSoftware.PdfEngine.DependencyInjection
{
    /// <summary>
    /// Provides extension methods for registering PDF services
    /// with the Microsoft dependency injection container.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the PDF document generation services.
        /// </summary>
        /// <param name="services">
        /// The service collection to which the PDF services will be added.
        /// </param>
        /// <returns>
        /// The original service collection so that additional registrations
        /// can be chained.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="services"/> is null.
        /// </exception>
        public static IServiceCollection AddCompanyPdf(this IServiceCollection services)
        {
            ArgumentNullException.ThrowIfNull(services);
            services.AddTransient<IPdfDocument, PdfDocument>();
            return services;
        }
    }
}
