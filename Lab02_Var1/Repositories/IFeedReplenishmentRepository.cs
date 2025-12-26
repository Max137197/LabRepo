using Entities;

namespace Repositories
{
    internal interface IFeedReplenishmentRepository
    {
        void CreateFeedReplenishment(FeedReplenishment feedReplenishment);
        void DeleteFeedReplenishment(int id);
        IEnumerable<FeedReplenishment> ReadFeedReplenishment(DateTime? dateForm = null, DateTime? dateTo = null, int? feedId = null, int? employeeId = null);
    }
}
