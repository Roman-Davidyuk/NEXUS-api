using Domain.Medias;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IMediaRepository
{
    Task<Option<Media>> GetByIdWithTracking(MediaId id, CancellationToken cancellationToken);
    Task<Media> Add(Media media, CancellationToken cancellationToken);
    Task<Media> Update(Media media, CancellationToken cancellationToken);
    Task<Media> Delete(Media media, CancellationToken cancellationToken);
}