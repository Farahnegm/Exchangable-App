
using Exchangable_App.Application.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Exchangable_App.Application.Extenstions
{
    public static class ServiceCollectionExtension
    {
        public static void AddApplication(this IServiceCollection services)
        {
          services.AddValidatorsFromAssemblyContaining<UserValidation>();
         

        }
    }
}