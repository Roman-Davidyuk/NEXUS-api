using Domain.UserProfiles;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IUserProfileRepository
{
    Task<Option<UserProfile>> GetByIdWithTracking(UserProfileId id, CancellationToken cancellationToken);
    Task<UserProfile> Add(UserProfile userProfile, CancellationToken cancellationToken);
    Task<UserProfile> Update(UserProfile userProfile, CancellationToken cancellationToken);
    Task<UserProfile> Delete(UserProfile userProfile, CancellationToken cancellationToken);
}