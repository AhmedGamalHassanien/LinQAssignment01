using System;
using System.Collections.Generic;
using System.Linq;

namespace ASSLINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== LINQ Assignment 01 Solutions ===\n");

            #region LINQ - Restriction Operators

            #region Question 1: Find all products that are out of stock
            Console.WriteLine("=== RESTRICTION OPERATORS ===\n");
            Console.WriteLine("1. Products that are out of stock:");

            var outOfStockProducts = from product in ListGenerators.ProductList
                                     where product.UnitsInStock == 0
                                     select product;

            foreach (var product in outOfStockProducts)
            {
                Console.WriteLine($"   - {product.ProductName} (ID: {product.ProductID})");
            }
            Console.WriteLine();
            #endregion

            #region Question 2: Find all products that are in stock and cost more than 3.00 per unit
            Console.WriteLine("2. Products in stock that cost more than $3.00:");

            var expensiveInStockProducts = from product in ListGenerators.ProductList
                                           where product.UnitsInStock > 0 && product.UnitPrice > 3.00M
                                           select product;

            foreach (var product in expensiveInStockProducts)
            {
                Console.WriteLine($"   - {product.ProductName}: ${product.UnitPrice} ({product.UnitsInStock} in stock)");
            }
            Console.WriteLine();
            #endregion

            #region Question 3: Returns digits whose name is shorter than their value
            Console.WriteLine("3. Digits whose name is shorter than their value:");

            string[] digitNames = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var shortNameDigits = from digit in digitNames.Select((name, index) => new { Name = name, Value = index })
                                  where digit.Name.Length < digit.Value
                                  select digit;

            foreach (var digit in shortNameDigits)
            {
                Console.WriteLine($"   - {digit.Value}: \"{digit.Name}\" (length: {digit.Name.Length})");
            }
            Console.WriteLine();
            #endregion

            #endregion

            #region LINQ - Element Operators

            #region Question 1: Get first Product out of Stock
            Console.WriteLine("=== ELEMENT OPERATORS ===\n");
            Console.WriteLine("1. First product out of stock:");

            var firstOutOfStock = (from product in ListGenerators.ProductList
                                   where product.UnitsInStock == 0
                                   select product).FirstOrDefault();

            if (firstOutOfStock != null)
            {
                Console.WriteLine($"   - {firstOutOfStock.ProductName} (ID: {firstOutOfStock.ProductID})");
            }
            else
            {
                Console.WriteLine("   - No products out of stock found");
            }
            Console.WriteLine();
            #endregion

            #region Question 2: Return the first product whose Price > 1000, unless there is no match, in which case null is returned
            Console.WriteLine("2. First product with price > $1000:");

            var expensiveProduct = (from product in ListGenerators.ProductList
                                    where product.UnitPrice > 1000M
                                    select product).FirstOrDefault();

            if (expensiveProduct != null)
            {
                Console.WriteLine($"   - {expensiveProduct.ProductName}: ${expensiveProduct.UnitPrice}");
            }
            else
            {
                Console.WriteLine("   - No product found with price > $1000 (returns null)");
            }
            Console.WriteLine();
            #endregion

            #region Question 3: Retrieve the second number greater than 5
            Console.WriteLine("3. Second number greater than 5:");

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var numbersGreaterThan5 = from num in numbers
                                      where num > 5
                                      select num;

            var secondNumber = numbersGreaterThan5.Skip(1).FirstOrDefault();

            Console.WriteLine($"   - Numbers greater than 5: [{string.Join(", ", numbersGreaterThan5)}]");
            Console.WriteLine($"   - Second number greater than 5: {secondNumber}");
            #endregion

            #endregion

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}