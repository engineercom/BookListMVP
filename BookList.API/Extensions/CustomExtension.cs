using BookList.Application.Interfaces;
using BookList.Application.Services;
using BookList.Infrastructure.Interfaces;
using BookList.Infrastructure.Repositories;
using System.Runtime.CompilerServices;

namespace BookList.API.Extensions;

public static class CustomExtension
{
    public static IServiceCollection AddCustomExtension(this IServiceCollection services)
    {

       
      

        return services;
    }
}
