using Microsoft.Extensions.DependencyInjection;
using System;

namespace IPE.SmsIrClient.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSmsIr(
            this IServiceCollection services,
            string apiKey,
            ServiceLifetime serviceLifetime = ServiceLifetime.Singleton)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("API key cannot be null or whitespace.", nameof(apiKey));

            services.Add(new ServiceDescriptor(typeof(SmsIr), _ => new SmsIr(apiKey), serviceLifetime));

            return services;
        }
    }
}
