using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Security.Interfaces;
using Infrastructure.Persistence.Converters;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Persistence;

public static class ConfigurePersistence
{
    public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var dataSourceBuild = new NpgsqlDataSourceBuilder(configuration.GetConnectionString("Default"));
        dataSourceBuild.EnableDynamicJson();
        var dataSource = dataSourceBuild.Build();

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(w => w.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning)));

        services.AddScoped<ApplicationDbContextInitializer>();
        services.AddRepositories();
        services.AddServices();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<RoleRepository>();
        services.AddScoped<IRoleRepository>(provider => provider.GetRequiredService<RoleRepository>());
        services.AddScoped<IRoleQueries>(provider => provider.GetRequiredService<RoleRepository>());

        services.AddScoped<UserRepository>();
        services.AddScoped<IUserRepository>(provider => provider.GetRequiredService<UserRepository>());
        services.AddScoped<IUserQueries>(provider => provider.GetRequiredService<UserRepository>());
        
        services.AddScoped<UserProfileRepository>();
        services.AddScoped<IUserProfileRepository>(provider => provider.GetRequiredService<UserProfileRepository>());
        services.AddScoped<IUserProfileQueries>(provider => provider.GetRequiredService<UserProfileRepository>());

        // --- Friendships & Chats ---
        services.AddScoped<FriendshipRepository>();
        services.AddScoped<IFriendshipRepository>(provider => provider.GetRequiredService<FriendshipRepository>());
        services.AddScoped<IFriendshipQueries>(provider => provider.GetRequiredService<FriendshipRepository>());

        services.AddScoped<ChatRepository>();
        services.AddScoped<IChatRepository>(provider => provider.GetRequiredService<ChatRepository>());
        services.AddScoped<IChatQueries>(provider => provider.GetRequiredService<ChatRepository>());

        services.AddScoped<ChatParticipantRepository>();
        services.AddScoped<IChatParticipantRepository>(provider => provider.GetRequiredService<ChatParticipantRepository>());
        services.AddScoped<IChatParticipantQueries>(provider => provider.GetRequiredService<ChatParticipantRepository>());

        services.AddScoped<MessageRepository>();
        services.AddScoped<IMessageRepository>(provider => provider.GetRequiredService<MessageRepository>());
        services.AddScoped<IMessageQueries>(provider => provider.GetRequiredService<MessageRepository>());

        // --- Games, Studios & Metadata ---
        services.AddScoped<StudioRepository>();
        services.AddScoped<IStudioRepository>(provider => provider.GetRequiredService<StudioRepository>());
        services.AddScoped<IStudioQueries>(provider => provider.GetRequiredService<StudioRepository>());

        services.AddScoped<GameRepository>();
        services.AddScoped<IGameRepository>(provider => provider.GetRequiredService<GameRepository>());
        services.AddScoped<IGameQueries>(provider => provider.GetRequiredService<GameRepository>());

        services.AddScoped<SystemRequirementRepository>();
        services.AddScoped<ISystemRequirementRepository>(provider => provider.GetRequiredService<SystemRequirementRepository>());
        services.AddScoped<ISystemRequirementQueries>(provider => provider.GetRequiredService<SystemRequirementRepository>());

        services.AddScoped<MediaRepository>();
        services.AddScoped<IMediaRepository>(provider => provider.GetRequiredService<MediaRepository>());
        services.AddScoped<IMediaQueries>(provider => provider.GetRequiredService<MediaRepository>());

        services.AddScoped<TagRepository>();
        services.AddScoped<ITagRepository>(provider => provider.GetRequiredService<TagRepository>());
        services.AddScoped<ITagQueries>(provider => provider.GetRequiredService<TagRepository>());

        services.AddScoped<GameTagRepository>();
        services.AddScoped<IGameTagRepository>(provider => provider.GetRequiredService<GameTagRepository>());
        services.AddScoped<IGameTagQueries>(provider => provider.GetRequiredService<GameTagRepository>());

        // --- Store & Orders ---
        services.AddScoped<OrderRepository>();
        services.AddScoped<IOrderRepository>(provider => provider.GetRequiredService<OrderRepository>());
        services.AddScoped<IOrderQueries>(provider => provider.GetRequiredService<OrderRepository>());

        services.AddScoped<OrderItemRepository>();
        services.AddScoped<IOrderItemRepository>(provider => provider.GetRequiredService<OrderItemRepository>());
        services.AddScoped<IOrderItemQueries>(provider => provider.GetRequiredService<OrderItemRepository>());

        // --- Library & Achievements ---
        services.AddScoped<LibraryItemRepository>();
        services.AddScoped<ILibraryItemRepository>(provider => provider.GetRequiredService<LibraryItemRepository>());
        services.AddScoped<ILibraryItemQueries>(provider => provider.GetRequiredService<LibraryItemRepository>());

        services.AddScoped<AchievementRepository>();
        services.AddScoped<IAchievementRepository>(provider => provider.GetRequiredService<AchievementRepository>());
        services.AddScoped<IAchievementQueries>(provider => provider.GetRequiredService<AchievementRepository>());

        services.AddScoped<UserAchievementRepository>();
        services.AddScoped<IUserAchievementRepository>(provider => provider.GetRequiredService<UserAchievementRepository>());
        services.AddScoped<IUserAchievementQueries>(provider => provider.GetRequiredService<UserAchievementRepository>());

        // --- Reviews ---
        services.AddScoped<ReviewRepository>();
        services.AddScoped<IReviewRepository>(provider => provider.GetRequiredService<ReviewRepository>());
        services.AddScoped<IReviewQueries>(provider => provider.GetRequiredService<ReviewRepository>());
        
    }

    private static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
    }
}