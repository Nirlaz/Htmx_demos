using Business.BookService;
using Microsoft.Extensions.DependencyInjection;


namespace Business
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IBookServices, BookServices>();

            return services;
        }
    }
}
