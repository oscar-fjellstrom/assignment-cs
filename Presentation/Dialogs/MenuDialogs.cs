namespace Presentation.ConsoleApp.Dialogs
{
    public class MenuDialogs
    {
        private readonly ProductDialogs _productDialogs;

        public MenuDialogs(ProductDialogs productDialogs)
        {
            _productDialogs = productDialogs;
        }

        public void MenuOptionsDialog()
        {
            Console.Clear();
            Console.WriteLine("==== MENU OPTIONS ====");
            Console.WriteLine("1. View Product List");
            Console.WriteLine("2. Add New Product");

            Console.Write("\nChoose Option: ");
            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    _productDialogs.ListProductsDialog();
                    break;

                case "2":
                    _productDialogs.AddProductToListDialog();
                    break;

                default:
                    Console.WriteLine("❌ Invalid choice. Try again.");
                    Console.ReadKey();
                    break;
            }
        }
        public void Run()
        {
            while (true)
            {
                MenuOptionsDialog();
            }
        }
    }
}