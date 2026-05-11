using System;
using System.Collections.Generic;

namespace PetSupplyStore
{
    // INTERFACES
    interface IDiscountable
    {
        void ApplyDiscount(double percentage);
        double GetFinalPrice();
    }

    interface IStockManageable
    {
        void IncreaseStock(int amount);
        void DecreaseStock(int amount);
    }

    // ABSTRACT CLASS
    abstract class Product : IDiscountable, IStockManageable
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string AnimalType { get; set; } = "";
        public string Category { get; set; } = "";
        public double Price { get; set; }
        public double Discount { get; set; }
        public int Stock { get; set; }

        // CONSTRUCTOR
        public Product(int id, string name, string animalType,
            string category, double price, int stock)
        {
            Id = id;
            Name = name;
            AnimalType = animalType;
            Category = category;
            Price = price;
            Stock = stock;
        }

        // DISCOUNT
        public virtual void ApplyDiscount(double percentage)
        {
            if (percentage < 0 || percentage > 100)
                throw new Exception("Invalid Discount!");

            Discount = percentage;
        }

        // FINAL PRICE
        public double GetFinalPrice()
        {
            return Price - (Price * Discount / 100);
        }

        // STOCK METHODS
        public void IncreaseStock(int amount)
        {
            if (amount <= 0)
                throw new Exception("Invalid Amount!");

            Stock += amount;
        }

        public void DecreaseStock(int amount)
        {
            if (amount <= 0 || amount > Stock)
                throw new Exception("Invalid Stock Amount!");

            Stock -= amount;
        }

        // DISPLAY
        public override string ToString()
        {
            string status = Stock < 5 ? "LOW STOCK" : "Available";

            return "\n======================================" +
                   "\nID           : " + Id +
                   "\nName         : " + Name +
                   "\nAnimal Type  : " + AnimalType +
                   "\nCategory     : " + Category +
                   "\nPrice        : " + Price + " BDT" +
                   "\nDiscount     : " + Discount + "%" +
                   "\nFinal Price  : " + GetFinalPrice() + " BDT" +
                   "\nStock        : " + Stock +
                   "\nStatus       : " + status +
                   "\n======================================";
        }
    }

    // DERIVED CLASSES
    class DogProduct : Product
    {
        public DogProduct(int id, string name, string category,
            double price, int stock)
            : base(id, name, "Dog", category, price, stock) { }
    }

    class CatProduct : Product
    {
        public CatProduct(int id, string name, string category,
            double price, int stock)
            : base(id, name, "Cat", category, price, stock) { }
    }

    class BirdProduct : Product
    {
        public BirdProduct(int id, string name, string category,
            double price, int stock)
            : base(id, name, "Bird", category, price, stock) { }
    }

    // SERVICE CLASS
    class ProductService
    {
        List<Product> products = new List<Product>();

        // SAMPLE PRODUCTS
        public ProductService()
        {
            products.Add(new DogProduct(1, "Premium Dog Food", "Food", 2500, 10));
            products.Add(new CatProduct(2, "Cat Toy Ball", "Toy", 500, 15));
            products.Add(new BirdProduct(3, "Bird Cage", "Accessory", 3500, 3));
        }

        // ADD PRODUCT
        public void AddProduct(Product product)
        {
            products.Add(product);
            Console.WriteLine("\nProduct Added Successfully!");
        }

        // VIEW PRODUCTS
        public void ViewProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("\nNo Products Available!");
                return;
            }

            foreach (Product product in products)
                Console.WriteLine(product);
        }

        // SEARCH PRODUCT
        public void SearchByAnimalType(string animalType)
        {
            bool found = false;

            foreach (Product product in products)
            {
                if (product.AnimalType.ToLower() == animalType.ToLower())
                {
                    Console.WriteLine(product);
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("\nNo Product Found!");
        }

        // FIND PRODUCT
        public Product? FindProduct(int id)
        {
            foreach (Product product in products)
            {
                if (product.Id == id)
                    return product;
            }

            return null;
        }

        // APPLY DISCOUNT
        public void ApplyDiscount(int id, double discount)
        {
            Product? product = FindProduct(id);

            if (product == null)
            {
                Console.WriteLine("\nProduct Not Found!");
                return;
            }

            product.ApplyDiscount(discount);

            Console.WriteLine("\nDiscount Applied Successfully!");
        }

        // INCREASE STOCK
        public void IncreaseStock(int id, int amount)
        {
            Product? product = FindProduct(id);

            if (product == null)
            {
                Console.WriteLine("\nProduct Not Found!");
                return;
            }

            product.IncreaseStock(amount);

            Console.WriteLine("\nStock Increased Successfully!");
        }

        // DECREASE STOCK
        public void DecreaseStock(int id, int amount)
        {
            Product? product = FindProduct(id);

            if (product == null)
            {
                Console.WriteLine("\nProduct Not Found!");
                return;
            }

            product.DecreaseStock(amount);

            Console.WriteLine("\nStock Decreased Successfully!");
        }

        // UPDATE PRICE
        public void UpdatePrice(int id, double newPrice)
        {
            Product? product = FindProduct(id);

            if (product == null)
            {
                Console.WriteLine("\nProduct Not Found!");
                return;
            }

            if (newPrice < 0)
                throw new Exception("Invalid Price!");

            product.Price = newPrice;

            Console.WriteLine("\nPrice Updated Successfully!");
        }

        // DELETE PRODUCT
        public void DeleteProduct(int id)
        {
            Product? product = FindProduct(id);

            if (product == null)
            {
                Console.WriteLine("\nProduct Not Found!");
                return;
            }

            products.Remove(product);

            Console.WriteLine("\nProduct Deleted Successfully!");
        }
    }

    // MAIN CLASS
    class Program
    {
        static void Main(string[] args)
        {
            ProductService service = new ProductService();

            while (true)
            {
                try
                {
                    Console.WriteLine("\n======================================");
                    Console.WriteLine("      PET SUPPLY STORE SYSTEM");
                    Console.WriteLine("======================================");

                    Console.WriteLine("1. Add Product");
                    Console.WriteLine("2. View Products");
                    Console.WriteLine("3. Search By Animal Type");
                    Console.WriteLine("4. Apply Discount");
                    Console.WriteLine("5. Increase Stock");
                    Console.WriteLine("6. Decrease Stock");
                    Console.WriteLine("7. Update Product Price");
                    Console.WriteLine("8. Delete Product");
                    Console.WriteLine("9. Exit");

                    Console.Write("\nEnter Choice: ");

                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:

                            Console.Write("\nEnter Product ID: ");
                            int id = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Enter Product Name: ");
                            string name = Console.ReadLine() ?? "";

                            Console.Write("Enter Animal Type (Dog/Cat/Bird): ");
                            string type = Console.ReadLine() ?? "";

                            Console.Write("Enter Category: ");
                            string category = Console.ReadLine() ?? "";

                            Console.Write("Enter Price: ");
                            double price = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter Stock Quantity: ");
                            int stock = Convert.ToInt32(Console.ReadLine());

                            if (type.ToLower() == "dog")
                                service.AddProduct(
                                    new DogProduct(id, name, category, price, stock));

                            else if (type.ToLower() == "cat")
                                service.AddProduct(
                                    new CatProduct(id, name, category, price, stock));

                            else if (type.ToLower() == "bird")
                                service.AddProduct(
                                    new BirdProduct(id, name, category, price, stock));

                            else
                                Console.WriteLine("\nInvalid Animal Type!");

                            break;

                        case 2:

                            service.ViewProducts();
                            break;

                        case 3:

                            Console.Write("\nEnter Animal Type: ");
                            string animalType = Console.ReadLine() ?? "";

                            service.SearchByAnimalType(animalType);
                            break;

                        case 4:

                            Console.Write("\nEnter Product ID: ");
                            int discountId = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Enter Discount Percentage: ");
                            double discount = Convert.ToDouble(Console.ReadLine());

                            service.ApplyDiscount(discountId, discount);
                            break;

                        case 5:

                            Console.Write("\nEnter Product ID: ");
                            int incId = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Enter Stock Amount: ");
                            int incAmount = Convert.ToInt32(Console.ReadLine());

                            service.IncreaseStock(incId, incAmount);
                            break;

                        case 6:

                            Console.Write("\nEnter Product ID: ");
                            int decId = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Enter Stock Amount: ");
                            int decAmount = Convert.ToInt32(Console.ReadLine());

                            service.DecreaseStock(decId, decAmount);
                            break;

                        case 7:

                            Console.Write("\nEnter Product ID: ");
                            int upId = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Enter New Price: ");
                            double newPrice = Convert.ToDouble(Console.ReadLine());

                            service.UpdatePrice(upId, newPrice);
                            break;

                        case 8:

                            Console.Write("\nEnter Product ID: ");
                            int delId = Convert.ToInt32(Console.ReadLine());

                            service.DeleteProduct(delId);
                            break;

                        case 9:

                            Console.WriteLine("\nThank You For Using The System!");
                            return;

                        default:

                            Console.WriteLine("\nInvalid Choice!");
                            break;
                    }
                }

                catch (FormatException)
                {
                    Console.WriteLine("\nInvalid Input Format!");
                }

                catch (Exception ex)
                {
                    Console.WriteLine("\nError: " + ex.Message);
                }
            }
        }
    }
}