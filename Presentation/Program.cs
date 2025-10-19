using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Presentation.ConsoleApp.Dialogs;

/* Tog hjälp av brorsan och även CHATGPT utan att falla i en rabbithole. Kunde inte hitta varför IFileService, FileService, IProductService och ProductService
 * konstant lös rött. Visade sig att Infrastructure och Persentation, hamnade i en krock när jag startade appen. Fick lägga till:	
 
  <ProjectReference Include="..\Infrastructure\Infrastructure.csproj" />
  </ItemGroup>

i Presentation, så funkade det bättre sen.

*/

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddSingleton<IFileService, FileService>();
        services.AddSingleton<IProductService, ProductService>();

        services.AddTransient<ProductDialogs>();
        services.AddTransient<MenuDialogs>();
    })
    .Build();

var menu = host.Services.GetRequiredService<MenuDialogs>();
menu.Run();