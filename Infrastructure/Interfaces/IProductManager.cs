using Infrastructure.Models;

namespace Infrastructure.Interfaces
{
    public interface IProductManager
    {
        bool AddToProductList(ProductCreateRequest newProduct);
        IEnumerable<Product> GetProductlist();
    }
}