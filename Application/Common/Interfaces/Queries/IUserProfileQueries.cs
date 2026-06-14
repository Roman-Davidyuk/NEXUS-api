using Domain.UserProfiles;
using Domain.Users;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IUserProfileQueries
{
    Task<IReadOnlyList<UserProfile>> GetAll(CancellationToken cancellationToken);
    Task<Option<UserProfile>> GetById(UserProfileId id, CancellationToken cancellationToken);
    Task<Option<UserProfile>> GetByUserId(UserId userId, CancellationToken cancellationToken);
    Task<Option<UserProfile>> GetSummaryById(UserProfileId id, CancellationToken cancellationToken);
}