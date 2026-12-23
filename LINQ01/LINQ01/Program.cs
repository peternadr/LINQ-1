using LINQ01.DataSource;
using LINQ01.Models;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Numerics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace LINQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            //1. Get all products from the "Seafood" category. Print each 
            //product's name and price.
            //var seafoodProducts = Source.ProductList.Where(p => p.Category == "Seafood");
            //foreach (var product in seafoodProducts)
            //{
            //    Console.WriteLine($"Product: {product.ProductName}, Price: {product.UnitPrice}");
            //}
            #endregion

            #region Question 02
            //2. Get a list of only the product names from ProductList. Print 
            //each name. 
            //var productNames = Source.ProductList.Select(p => p.ProductName);
            //foreach (var name in productNames)
            //{
            //    Console.WriteLine(name);
            //}
            #endregion

            #region Question 03
            //3. Sort all products by UnitPrice (ascending). Print each 
            //product's name and price. 
            //var SortedProducts = Source.ProductList.OrderBy(p=> p.UnitPrice);
            //foreach (var product in SortedProducts)
            //{
            //    Console.WriteLine($"Product: {product.ProductName}, Price: {product.UnitPrice}");
            //}
            #endregion

            #region Question 04
            //4. Get all products where UnitPrice is between 10 and 30 
            //var productsInRange = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            //foreach (var product in productsInRange)
            //{
            //    Console.WriteLine($"Product: {product.ProductName}, Price: {product.UnitPrice}");
            //}
            #endregion

            #region Question 05
            //5. Get all products that are in stock (UnitsInStock > 0) and 
            //belong to the "Condiments" category.
            //var condimentsInStock = Source.ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
            //foreach (var item in condimentsInStock)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 06
            //6. Create a new anonymous type with three properties: 
            //● Name → the product name
            //● Price → the unit price
            //● StockStatus → a string: "Available" if UnitsInStock > 0, 
            //otherwise "Out of Stock"
            //● Print the result.
            //var productInfo = Source.ProductList.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //});
            #endregion

            #region Question 07
            //7. Print each product's name along with its position (1-based) 
            //in the list. Expected format: 1.Chai, 2.Chang, etc.
            //var productNamesWithPosition = Source.ProductList.Select((p, index) => new { Position = index + 1, Name = p.ProductName });
            //foreach (var item in productNamesWithPosition)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question 08
            //8. Sort ProductList by Category ascending, then within each 
            //category, sort by UnitPrice descending. 
            //var sortedProducts = Source.ProductList
            //    .OrderBy(p => p.Category)
            //    .ThenByDescending(p => p.UnitPrice);
            //foreach (var item in sortedProducts)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 09
            //9. Get all products from the "Beverages" category, sorted by 
            //UnitsInStock descending. Print name and stock. 
            //var beveragesInStock = Source.ProductList
            //    .Where(p => p.Category == "Beverages")
            //    .OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in beveragesInStock)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 10
            //10. Using QUERY SYNTAX with a compound from clause, list 
            //all orders placed in 1997 or later showing CustomerID and
            //OrderDate.
            //var result = from customer in Source.CustomerList
            //             from order in customer.Orders
            //             where order.OrderDate.Year >= 1997
            //             select new
            //             {
            //                 customer.CustomerID,
            //                 order.OrderDate
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 11
            //11. Show position number alongside ProductName 
            //var result =
            //    from product in Source.ProductList.Select((p, index) => new
            //    {
            //        Position = index + 1,
            //        ProductName = p.ProductName
            //    })
            //    select product;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 12
            //12. Sort first by-word length and then by a 
            //case -insensitive sort of the words in an array.
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result =
            //    from word in Arr
            //    orderby word.Length, word.ToLower()
            //    select word;

            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion

            #region Question 13
            //13. Create a list of all digits in the array whose second 
            //letter is 'i' that is reversed from the order in the
            //original array.
            var result =
                        (from word in Arr
                         where word.Length > 1 && word[1] == 'i'
                         select word).Reverse();

            foreach (var word in result)
            {
                Console.WriteLine(word);
            }

            #endregion
        }
    }
}
