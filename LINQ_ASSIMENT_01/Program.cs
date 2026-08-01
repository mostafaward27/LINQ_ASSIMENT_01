using static LINQ_ASSIMENT_01.DataSources.Source;
using LINQ_ASSIMENT_01.Models;
using LINQ_ASSIMENT_01.Helpers;
namespace LINQ_ASSIMENT_01;

internal class Program
{
    static void Main(string[] args)
    {
        #region Question 1
        // Question 1: Write a LINQ query to find the names and prices of all products in the "Seafood" category.
        //var res1 = ProductList
        //    .Where(p => p.Category == "Seafood")
        //    .Select(p => new { p.ProductName, p.UnitPrice });

        //foreach (var item in res1)
        //{
        //    Console.WriteLine($"{item.ProductName}: {item.UnitPrice}");
        //}

        #endregion
        #region Question 2
        // Question 2: Write a LINQ query to Display the names of all products
        //var res2 = ProductList
        //    .Select(p => p.ProductName);

        //foreach (var item in res2)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion
        #region Question 3
        //var res3 = ProductList
        //    .OrderBy(p => p.UnitPrice)
        //    .Select(p => new { p.ProductName , p.UnitPrice });

        //foreach (var item in res3)
        //{
        //    Console.WriteLine($"{item.ProductName}: {item.UnitPrice}");
        //}
        #endregion
        #region Question 4
        // Question 4: Write a LINQ query to find the products that have more than 10 units in stock and a unit price greater than 30.
        //var res4 = ProductList
        //    .Where(p => p.UnitsInStock > 10 && p.UnitPrice > 30);

        //foreach (var item in res4)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion
        #region Question 5
        // Question 5: Write a LINQ query to find the products that are in stock and belong to the "Condiments" category.
        //var res5 = ProductList
        //    .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

        //foreach (var item in res5)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion
        #region Question 6
        // Question 6: Write a LINQ query to find the names, prices, and stock status (in stock or out of stock) of all products.
        //var res6 = ProductList
        //    .Select( p => new
        //    {
        //        Name = p.ProductName,
        //        Price = p.UnitPrice,
        //        StockStatus = p.UnitsInStock > 0 ? "In Stock" : "Out of Stock"
        //    });

        //foreach (var item in res6)
        //{
        //    Console.WriteLine($"{item.Name}: {item.Price} - {item.StockStatus}");
        //}
        #endregion
        #region Question 7
        // Question 7: Write a LINQ query to display the product names along with their corresponding index numbers (starting from 1).
        //var res7 = ProductList
        //    .Select((p, index) => new { Index = index+1, Product = p.ProductName });

        //foreach (var item in res7)
        //{
        //    Console.WriteLine($"{item.Index}. Product: {item.Product}");
        //}
        #endregion
        #region Question 8
        // Question 8: Write a LINQ query to sort the products by category in ascending order, and then by unit price in descending order within each category.
        //var res8 = ProductList
        //    .OrderBy(p => p.Category)
        //    .ThenByDescending(p => p.UnitPrice);

        //foreach (var item in res8)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion
        #region Question 9
        // Question 9: Write a LINQ query to find the names and stock quantities of all products in the "Beverages" category, sorted by unit price in descending order.
        //var res9 = ProductList
        //    .Where(p => p.Category == "Beverages")
        //    .OrderByDescending(p => p.UnitPrice)
        //    .Select(p => new { p.ProductName, p.UnitsInStock });

        //foreach (var item in res9)
        //{
        //    Console.WriteLine($"{item.ProductName}: {item.UnitsInStock}");
        //}
        #endregion
        #region Question 10
        // Question 10: Write a LINQ query to find the customer IDs and order dates of all orders placed in the year 1997 or later.
        //var res10 = from c in CustomerList
        //            from o in c.Orders
        //            where o.OrderDate.Year >= 1997 
        //            select new { c.CustomerID, o.OrderDate };
        //foreach (var item in res10)
        //{
        //    Console.WriteLine($"{item.CustomerID}: {item.OrderDate:d}");
        //}
        #endregion
        #region Question 11
        // Question 11: Write a LINQ query to display the product names along with their corresponding index numbers (starting from 1).
        //var res11 = ProductList
        //    .Select((p,i) => new { Index = i+1, Product = p.ProductName });

        //foreach (var item in res11)
        //{
        //    Console.WriteLine($"{item.Index}. Product: {item.Product}");
        //}
        #endregion
        #region Question 12
        // Question 12: Write a LINQ query to sort the following array of strings first by length and then by alphabetical order (case-insensitive).
        //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

        //var res12 = Arr
        //    .OrderBy(w => w.Length)
        //    .ThenBy(w => w , StringComparer.OrdinalIgnoreCase);

        //foreach (var item in res12)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion
        #region Question 13
        // Question 13: Write a LINQ query to find the strings in the following array that have 'i' as the second character, and then reverse the order of the results.
        //string[] digits ={"zero", "one", "two", "three", "four","five", "six", "seven", "eight", "nine"};

        //var res13 = digits
        //    .Where(d => d[1] == 'i')
        //    .Reverse();

        //foreach (var item in res13)
        //{
        //    Console.WriteLine(item); 
        //}
        #endregion
    }
}

