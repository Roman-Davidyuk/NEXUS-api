using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Achievements;
using Domain.UserAchievements;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class UserAchievementRepository(ApplicationDbContext context) : IUserAchievementRepository, IUserAchievementQueries
{
    public async Task<IReadOnlyList<UserAchievement>> GetAll(CancellationToken cancellationToken)
    {
        return await context.UserAchievements
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Achievement)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<UserAchievement>> GetById(UserAchievementId id, CancellationToken cancellationToken)
    {
        var entity = await context.UserAchievements
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Achievement)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<UserAchievement>() : Option.Some(entity);
    }

    public async Task<IReadOnlyList<UserAchievement>> GetByUserId(UserId userId, CancellationToken cancellationToken)
    {
        return await context.UserAchievements
            .AsNoTracking()
            .Include(x => x.Achievement)
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserAchievement>> GetByAchievementId(AchievementId achievementId, CancellationToken cancellationToken)
    {
        return await context.UserAchievements
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.AchievementId == achievementId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<UserAchievement>> GetByIdWithTracking(UserAchievementId id, CancellationToken cancellationToken)
    {
        var entity = await context.UserAchievements
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<UserAchievement>() : Option.Some(entity);
    }
    
    public async Task<Option<UserAchievement>> GetByUserAndAchievementId(UserId userId, AchievementId achievementId, CancellationToken cancellationToken)
    {
        var entity = await context.UserAchievements
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId && x.AchievementId == achievementId, cancellationToken);

        return entity == null ? Option.None<UserAchievement>() : Option.Some(entity);
    }

    public async Task<UserAchievement> Add(UserAchievement userAchievement, CancellationToken cancellationToken)
    {
        await context.UserAchievements.AddAsync(userAchievement, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return userAchievement;
    }

    public async Task<UserAchievement> Delete(UserAchievement userAchievement, CancellationToken cancellationToken)
    {
        context.UserAchievements.Remove(userAchievement);
        await context.SaveChangesAsync(cancellationToken);
        return userAchievement;
    }
}