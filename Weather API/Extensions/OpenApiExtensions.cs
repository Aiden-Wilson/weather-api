using Microsoft.Extensions.Http.Resilience;
using Microsoft.OpenApi;
using Polly;
using System.Text.Json.Nodes;
using Weather_API.DataAccess.Repository;
using Weather_API.Exceptions;
using Weather_API.Mappers;
using Weather_API.Nomalizers;
using Weather_API.Providers;
using Weather_API.Resolvers;
using Weather_API.Services;

namespace Weather_API.Extensions
{
    public static class OpenApiExtensions
    {
        public static IServiceCollection AddOpenApiService(this IServiceCollection services)
        {
            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Tags ??= new HashSet<OpenApiTag>();
                    document.Tags.Add(new OpenApiTag { Name = "Icons" });
                    document.Tags.Add(new OpenApiTag { Name = "Health" });
                    document.Paths["/static/icons/{code}.png"] = new OpenApiPathItem
                    {
                        Operations = new()
                        {
                            [HttpMethod.Get] = new OpenApiOperation
                            {
                                Tags = new HashSet<OpenApiTagReference>
                                {
                                    new OpenApiTagReference("Icons", document)
                                },
                                Summary = "Get weather icons",
                                Parameters =
                                [
                                    new OpenApiParameter
                                    {
                                        Name = "code",
                                        In = ParameterLocation.Path,
                                        Required = true,
                                        Schema = new OpenApiSchema
                                        {
                                            Type = JsonSchemaType.String
                                        }
                                    }
                                ],
                                Responses = new OpenApiResponses
                                {
                                    ["200"] = new OpenApiResponse
                                    {
                                        Description = "Иконка погоды",
                                        Content = new Dictionary<string, OpenApiMediaType>
                                        {
                                            ["image/png"] = new OpenApiMediaType
                                            {
                                                Schema = new OpenApiSchema
                                                {
                                                    Type = JsonSchemaType.String,
                                                    Format = "binary"
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    };

                    document.Paths["/health/live"] = new OpenApiPathItem
                    {
                        Operations = new()
                        {
                            [HttpMethod.Get] = new OpenApiOperation
                            {
                                Tags = new HashSet<OpenApiTagReference>
                                {
                                    new OpenApiTagReference("Health", document)
                                },
                                Summary = "Application liveness check",
                                Description = "Checks whether the application responds to HTTP requests without checking external dependencies.",
                                Responses = new OpenApiResponses
                                {
                                    ["200"] = new OpenApiResponse
                                    {
                                        Description = "Application is running",
                                        Content = new Dictionary<string, OpenApiMediaType>
                                        {
                                            ["text/plain"] = new OpenApiMediaType
                                            {
                                                Schema = new OpenApiSchema
                                                {
                                                    Type = JsonSchemaType.String
                                                },
                                                Example = JsonValue.Create("Healthy")
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    };

                    document.Paths["/health/ready"] = new OpenApiPathItem
                    {
                        Operations = new()
                        {
                            [HttpMethod.Get] = new OpenApiOperation
                            {
                                Tags = new HashSet<OpenApiTagReference>
                                {
                                    new OpenApiTagReference("Health", document)
                                },
                                Summary = "Application readiness check",
                                Description = "Checks whether the application can connect to the PostgreSQL database.",
                                Responses = new OpenApiResponses
                                {
                                    ["200"] = new OpenApiResponse
                                    {
                                        Description = "Database is available",
                                        Content = new Dictionary<string, OpenApiMediaType>
                                        {
                                            ["text/plain"] = new OpenApiMediaType
                                            {
                                                Schema = new OpenApiSchema
                                                {
                                                    Type = JsonSchemaType.String
                                                },
                                                Example = JsonValue.Create("Healthy")
                                            }
                                        }
                                    },
                                    ["503"] = new OpenApiResponse
                                    {
                                        Description = "Database is unavailable",
                                        Content = new Dictionary<string, OpenApiMediaType>
                                        {
                                            ["text/plain"] = new OpenApiMediaType
                                            {
                                                Schema = new OpenApiSchema
                                                {
                                                    Type = JsonSchemaType.String
                                                },
                                                Example = JsonValue.Create("Unhealthy")
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    };
                    return Task.CompletedTask;
                });
            });

            return services;
        }
    }
}
