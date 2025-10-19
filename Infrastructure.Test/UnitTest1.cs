using Infrastructure.Interfaces;
using Infrastructure.Models;
using Infrastructure.Services;

namespace Infrastructure.Tests;

internal class FakeFileService : IFileService
{
    private List<Product> _store;

    public FakeFileService(IEnumerable<Product>? seed = null)
    {
        _store = seed?.ToList() ?? new List<Product>();
    }

    public IReadOnlyList<Product> StoredProducts => _store;

    public IEnumerable<Product> ReadFromFile()
    {
        return _store.ToList();
    }

    public void SaveToFile(IEnumerable<Product> products)
    {
        _store = products.ToList();
    }
}

public class ProductServiceTests
{
    [Fact]
    public void AddProductToList_ShouldAssignGuid_AndPersistToFile()
    {


        // ARRANGE
        var fakeFile = new FakeFileService();
        var sut = new ProductService(fakeFile);
        var newProduct = new Product
        {
            Name = "Banana",
            Price = 12.50m,
            Description = "Gul och god"
        };

        // ACT
        sut.AddProductToList(newProduct);

        // ASSERT

        var saved = fakeFile.StoredProducts[0];

        Assert.Equal("Sko", saved.Name);
        Assert.Equal(12.50m, saved.Price);

        Assert.False(string.IsNullOrWhiteSpace(saved.Id));
        Assert.True(Guid.TryParse(saved.Id, out _));
    }

    [Fact]
    public void GetProductFromList_ShouldReturnProductsSortedByName()
    {
        // ARRANGE
        var seed = new List<Product>
        {
            new Product { Id = Guid.NewGuid().ToString(), Name = "Banan", Price = 99 },
            new Product { Id = Guid.NewGuid().ToString(), Name = "Äpple", Price = 10 },
            new Product { Id = Guid.NewGuid().ToString(), Name = "Apelsin", Price = 50 },
        };

        var fakeFile = new FakeFileService(seed);
        var sut = new ProductService(fakeFile);

        // ACT
        var result = sut.GetProductFromList().ToList();

        // ASSERT
        Assert.Equal(3, result.Count);
        Assert.Equal("Äpple", result[0].Name);
        Assert.Equal("Apelsin", result[1].Name);
        Assert.Equal("Banan", result[2].Name);
    }

    [Fact]
    public void ReadFromFile_WhenEmpty_ShouldReturnEmptyList()
    {
        // ARRANGE
        var fakeFile = new FakeFileService();
        var sut = new ProductService(fakeFile);

        // ACT
        var result = sut.GetProductFromList().ToList();

        // ASSERT
        Assert.Empty(result);
    }
}