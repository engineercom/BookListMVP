using BookList.Application.Interfaces;
using BookList.Application.Services;
using Microsoft.Extensions.DependencyInjection;


namespace BookList.Application.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IReviewService, ReviewService>();
            return services;

        }
    }
}
