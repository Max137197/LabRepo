using Entities;

namespace Repositories
{
    internal interface IFeedingAnimalRepository
    {
        void CreateFeedingAnimal(FeedingAnimal feedingAnimal);
        IEnumerable<FeedingAnimal> ReadFeedingAnimals(DateTime? dateForm = null, DateTime? dateTo = null, int? feedId = null, int? employeeId = null, int? animalId = null);
    }
}
