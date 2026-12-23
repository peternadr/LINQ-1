using LINQ01.DataSource;
using LINQ01.Models;
namespace LINQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            //1. Get all products from the "Seafood" category. Print each 
            //product's name and price.
            var seafoodProducts = Source.ProductList.Where(p => p.Category == "Seafood");
            //foreach (var product in seafoodProducts)
            //{
            //    Console.WriteLine($"Product: {product.ProductName}, Price: {product.UnitPrice}");
            //}
            #endregion

            #region Question 02
            //2. Get a list of only the product names from ProductList. Print 
            //each name. 
            var productNames = Source.ProductList.Select(p => p.ProductName);
            foreach (var name in productNames)
            {
                Console.WriteLine(name);
            }
            #endregion
        }
    }
}
