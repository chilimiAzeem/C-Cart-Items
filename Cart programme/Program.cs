using Cart_programme;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Cart_programme
{
    public class Product
    {
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public virtual double totalPrice()
        {
            double total = Price * Quantity;
            return total;
        }



    }
        }

       
    
public class discount :Product
{
    public double discountAmount { get; set; }

    public override double totalPrice()
    {
          double total = base.totalPrice();
            return total -(total* discountAmount / 100);
        }

}

    public class cart
    {
        public List<Product> products = new List<Product>();

        public void addprodcut(Product p)
        {
            products.Add(p);
            Console.WriteLine("Product added to cart");
        }

        public void removeproduct(Product p )
        {

        products.Remove(p);
        Console.WriteLine("Product removed from cart");
    }
    public void update_product( int id,string name ,double price ,int quantity )
    {
        var productToUpdate =products.FirstOrDefault(product =>product.Id==id);
        if(productToUpdate != null)
        {
            productToUpdate.Name = name;
            productToUpdate.Price = price;
            productToUpdate.Quantity = quantity;
            Console.WriteLine("Product updated in cart");
        }
        else
        {
            Console.WriteLine("Product not found in cart");
        }

    }

    
        

        public void displaycart()
        {
            Console.WriteLine("Products in cart:");

            if(products.Count == 0)
            {
               Console.WriteLine("Cart is empty");
            }
            else
            {
                foreach (Product p in products)
                {
                    Console.WriteLine($"Product ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Quantity: {p.Quantity}, Total Price: {p.totalPrice()}");
                }
            }


    }

    internal class Program
    {
        static void Main(string[] args)
        {
               
                Console.WriteLine ("Welcome to the shopping cart!");
                cart myCart = new cart();
                while (true) {
                try
                {
                    Console.WriteLine("1. Add product to cart");
                    Console.WriteLine("2. Display cart");
                    Console.WriteLine("3. Remove product from cart");
                    Console.WriteLine("4. Update product in cart");
                    Console.WriteLine("4. Exit");
                    Console.WriteLine("choose an option:");
                    int option = Convert.ToInt32(Console.ReadLine());

                    switch (option)
                    {

                        case 1:
                            Product p = new Product();
                            Console.WriteLine("Enter product ID:");
                            p.Id = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Enter product name:");
                            p.Name = Console.ReadLine();
                            Console.WriteLine("Enter product price:");
                            p.Price = int.Parse(Console.ReadLine());
                            Console.WriteLine("Enter product quantity:");
                            p.Quantity = Convert.ToInt32(Console.ReadLine());

                            myCart.addprodcut(p);
                            break;
                        case 2:
                            myCart.displaycart();

                            break;
                            
                        case 3:

                            Console.WriteLine("Enter product ID to remove:");
                            int id = Convert.ToInt32(Console.ReadLine());
                             Product remove = myCart.products.FirstOrDefault(prod => prod.Id == id);
                                myCart.removeproduct(remove);
                          if (remove != null)   
                                Console.WriteLine("products removed");
                            break;


                            case 4:
                            Console.WriteLine("Enter product ID to update:");
                            int updateId = Convert.ToInt32(Console.ReadLine());
                            
                            Console.WriteLine("Enter new product name:");
                            string updateName = Console.ReadLine(); 

                            Console.WriteLine("Enter new product price:");
                            double updatePrice = Convert.ToDouble(Console.ReadLine());

                            Console.WriteLine("Enter new product quantity:");
                            int updateQuantity = Convert.ToInt32(Console.ReadLine());

                            myCart.update_product(updateId,updateName,updatePrice,updateQuantity);

                            break;

                        case 5:
                            Console.WriteLine("Thank you for shopping with us!");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }


                    Console.WriteLine("Press any"+" " + " "+ "yes" +" "+" for  continue...");
                    string choice = Console.ReadLine();
                    if (choice.ToLower() == "yes")
                        {
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("Thank you for shopping with us!");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                }
                }
                    

                
            
                }        }
    
}
