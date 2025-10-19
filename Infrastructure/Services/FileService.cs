using Infrastructure.Interfaces;
using Infrastructure.Models;
using Newtonsoft.Json;

namespace Infrastructure.Services
{
    public class FileService : IFileService
    {
        private readonly string _directory = @"C:\Downloads\";
        private readonly string _filePath = @"C:\Downloads\products.json";

        public void SaveToFile(IEnumerable<Product> products)
        {
            Directory.CreateDirectory(_directory);
            var json = JsonConvert.SerializeObject(products, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }

        public IEnumerable<Product> ReadFromFile()
        {
            if (!File.Exists(_filePath))
                return new List<Product>();

            var content = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<IEnumerable<Product>>(content) ?? new List<Product>();
        }
    }
}