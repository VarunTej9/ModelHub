using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using ModelHub.Api.Contracts;
using ModelHub.Application.Interfaces;
using ModelHub.Application.Services;
using ModelHub.Infrastructure.Persistence;

namespace ModelHub.Api.DependencyInjection;

public static class InvestmentModelCreationSetup
{
    public static IServiceCollection AddInvestmentModelCreation(
        this IServiceCollection services)
    {
        services.AddScoped<
            IInvestmentModelCreationRepository,
            InvestmentModelCreationRepository>();

        services.AddScoped<
            IInvestmentModelCreationService,
            InvestmentModelCreationService>();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(item => item.Value?.Errors.Count > 0)
                    .ToDictionary(
                        item => item.Key,
                        item => item.Value!.Errors
                            .Select(error =>
                                string.IsNullOrWhiteSpace(error.ErrorMessage)
                                    ? "Invalid value."
                                    : error.ErrorMessage)
                            .ToArray());

                var response = new ErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Validation failed.",
                    context.HttpContext.TraceIdentifier,
                    errors);

                return new BadRequestObjectResult(response);
            };
        });

        return services;
    }
}
