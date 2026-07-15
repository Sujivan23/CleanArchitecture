using System.Reflection;
using BikeServicePOS.Application.Behaviors;
using BikeServicePOS.Application.Features.Customers.Commands;
using BikeServicePOS.Application.Features.Customers.Queries;
using BikeServicePOS.Application.Mappings;
using BikeServicePOS.Application.Validators.Customers;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace BikeServicePOS.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddAutoMapper(configuration =>
            {
                configuration.AddProfile<CustomerProfile>();
            });
            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(assembly);
                configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            services.AddScoped<IValidator<CreateCustomerCommand>, CreateCustomerCommandValidator>();
            services.AddScoped<IValidator<UpdateCustomerCommand>, UpdateCustomerCommandValidator>();
            services.AddScoped<IValidator<DeleteCustomerCommand>, DeleteCustomerCommandValidator>();
            services.AddScoped<IValidator<GetCustomerByIdQuery>, GetCustomerByIdQueryValidator>();

            return services;
        }
    }
}
