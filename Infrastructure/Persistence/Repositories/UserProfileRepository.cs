using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.UserProfiles;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Optional;

namespace Infrastructure.Persistence.Repositories;

public class UserProfileRepository(ApplicationDbContext context) : IUserProfileRepository, IUserProfileQueries
{
    public async Task<IReadOnlyList<UserProfile>> GetAll(CancellationToken cancellationToken)
    {
        return await context.UserProfiles
            .AsNoTracking()
            .Include(x => x.User)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<UserProfile>> GetById(UserProfileId id, CancellationToken cancellationToken)
    {
        var entity = await context.UserProfiles
            .AsNoTracking()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<UserProfile>() : Option.Some(entity);
    }

    public async Task<Option<UserProfile>> GetByUserId(UserId userId, CancellationToken cancellationToken)
    {
        var entity = await context.UserProfiles
            .AsNoTracking()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        return entity == null ? Option.None<UserProfile>() : Option.Some(entity);
    }

    public async Task<Option<UserProfile>> GetSummaryById(UserProfileId id, CancellationToken cancellationToken)
    {
        var entity = await context.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<UserProfile>() : Option.Some(entity);
    }

    public async Task<Option<UserProfile>> GetByIdWithTracking(UserProfileId id, CancellationToken cancellationToken)
    {
        var entity = await context.UserProfiles
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity == null ? Option.None<UserProfile>() : Option.Some(entity);
    }

    public async Task<UserProfile> Add(UserProfile userProfile, CancellationToken cancellationToken)
    {
        await context.UserProfiles.AddAsync(userProfile, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return userProfile;
    }

    public async Task<UserProfile> Update(UserProfile userProfile, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return userProfile;
    }

    public async Task<UserProfile> Delete(UserProfile userProfile, CancellationToken cancellationToken)
    {
        context.UserProfiles.Remove(userProfile);
        await context.SaveChangesAsync(cancellationToken);
        return userProfile;
    }
}