using System.Reflection;
using Amazon.Runtime;
using Amazon.S3;
using Application.Common.Behaviours;
using Application.Services.S3;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ConfigureApplication
{
    public static void AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        services.AddCloudflareR2(configuration);
        
    }

    private static void AddCloudflareR2(this IServiceCollection services, IConfiguration configuration)
    {
        var storageOptions = configuration.GetSection("Storage");

        var accountId = storageOptions["AccountId"];
        var accessKey = storageOptions["AccessKey"];
        var secretKey = storageOptions["SecretKey"];

        var s3Config = new AmazonS3Config
        {
            ServiceURL = $"https://{accountId}.r2.cloudflarestorage.com",

            AuthenticationRegion = "auto"
        };

        var credentials = new BasicAWSCredentials(accessKey, secretKey);

        services.AddSingleton<IAmazonS3>(sp => new AmazonS3Client(credentials, s3Config));

        services.AddScoped<IS3FileService, S3FileService>();
    }
}