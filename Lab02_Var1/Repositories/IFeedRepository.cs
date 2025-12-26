using Entities;

namespace Repositories
{
    internal interface IFeedRepository
    {
        void CreateFeed(Feed feed);
        void UpdateFeed(Feed feed);
        void DeleteFeed(int id);
        Feed ReadFeedById(int id);
        IEnumerable<Feed> ReadFeeds();
    }
}
