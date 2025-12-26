using Entities;

namespace Repositories
{
    internal interface IAnimalRepository
    {
        void CreateAnimal(Animal animal);
        void UpdateAnimal(Animal animal);
        void DeleteAnimal(int id);
        Animal ReadAnimalById(int id);
        IEnumerable<Animal> ReadAnimals();
    }
}
