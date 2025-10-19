namespace Infrastructure.Models;

/* Använde denna modell för att skilja inmatnigen från användaren och lagrad modell (Product). Tänkte ha den till VG biten, men behöll den efter jag gick tillbaka till G. */

public class ProductCreateRequest
{
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public string? Description { get; set; }
}