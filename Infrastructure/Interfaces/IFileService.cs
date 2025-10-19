using Infrastructure.Models;

namespace Infrastructure.Interfaces
{
    public interface IFileService
    {
        void SaveToFile(IEnumerable<Product> products);
        IEnumerable<Product> ReadFromFile();
    }
}