namespace inventoryControl_Csharp
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the inventory control");
            Console.WriteLine("---------- Menu ----------");
            Console.WriteLine("Choose your option: ");
            Console.WriteLine("1) Add products to the inventory.");
            Console.WriteLine("2) Search products in the inventory.");
            Console.WriteLine("3) Update products in the inventory.");
            Console.WriteLine("4) Calculate the total value in the inventory.");
            Console.WriteLine("---------------------------");
            Console.Write(" Write your option: ");

            if (!int.TryParse(Console.ReadLine(), out int option))
            {
                Console.WriteLine("Incorrect option.");
                return;
            }

            // List to storage all inventory
            List<object> products = new List<object>();
            
            
            // List of options:
            if (option == 1)
            {
                AddProduct(products);
            }
            else if (option == 2)
            {
                SearchProduct(products);
            }
            else if (option == 3)
            {

            }
            else if (option == 4)
            {

            }
            else if (option == 5)
            {

            }
            else
            {
                Console.WriteLine("You has chosen an incorrect option.");
            }
        }

        static void AddProduct(List<object> productsParam )
        {
            string answer;
            do
            {

                // Creating a dictionary to storage one product per time
                var newProduct = new Dictionary<string, object>();


                // Requesting products data:
                Console.Write(" Product Name: ");
                string productName = Console.ReadLine().ToLower();

                Console.Write(" Price: $ ");
                double price = double.Parse(Console.ReadLine());

                Console.Write(" Quantity: ");
                int quantity = int.Parse(Console.ReadLine());

                Console.WriteLine("----");


                // Adding these products to the newProductList
                newProduct.Add("Name", productName);
                newProduct.Add("Price", price);
                newProduct.Add("Quantity", quantity);

                // Adding product to the general list:
                productsParam.Add(newProduct);

                // Printing a resume:
                Console.WriteLine("Resume of your entry:");
                Console.WriteLine($"Product Name: {newProduct["Name"]}");
                Console.WriteLine($"Price: $ {newProduct["Price"]}");
                Console.WriteLine($"Quantity: {newProduct["Quantity"]}");

                // Counting how many products there are in the general list
                Console.WriteLine($"There are {productsParam.Count()} register(s) in the inventory.");

                // Question for exiting of the loop
                Console.WriteLine("Do you want to continue adding another product? (y/n) ");
                answer = Console.ReadLine().ToLower();

            } while (answer == "y");
        }

        static void SearchProduct(List<object> productsParam)
        {
            // Conditional if in a single line:
            if (productsParam.Count() <= 0)
            {
                Console.WriteLine("There aren't products in the inventory.");
            }
            else 
            {
                // Search by name:
                Console.Write(" Write the product name to search: ");
                string search = Console.ReadLine().ToLower();
                    
                foreach (var productObj in productsParam)
                {
                    var product = (Dictionary<string, object>)productObj;
                    
                    if ((string)product["Name"] == search)
                    {
                        Console.WriteLine("Details of your searched product: ");
                        Console.WriteLine($"Product Name: {product["Name"]}");
                        Console.WriteLine($"Price: ${product["Price"]}");
                        Console.WriteLine($"Quantity: {product["Quantity"]}");
                        return;
                    }    
                }

                Console.WriteLine("Product not found.");
            }
                
                
                



                

        }
    }
}