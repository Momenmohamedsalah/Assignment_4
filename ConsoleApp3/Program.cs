using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        //public static void PrintBookTitle(int[] numb)
        //{
        //    numb[0] -=5;           
        //}

        //public static bool TryGetPrice(string title, out double price)
        //{
        //    if (title == "Clean Code")
        //    {
        //        price = 25.5;
        //        return true;
        //    }
            
        //       price = 0;
        //       return false;            
        //}
        static void Main(string[] args)
        {
            //Question 01
            #region Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print the second price(index 1)
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            #endregion
            //Question 02
            #region Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.
            //int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            //Console.WriteLine(shelfCopies[1,0]);

            #endregion
            //Question 03
            #region Write a method called PrintWelcomeMessage that takes no parameters and prints "Welcome to the Library!".Call it from Main.
            //void printWelcomMassage()
            //{
            //    Console.WriteLine("Welcome to the Library!");
            //}
            //printWelcomMassage();
            #endregion
            //Question 04
            #region Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with "Clean Code".
            //void PrintBookTitle(string title)
            //{
            //    Console.WriteLine($"Book title: {title} ");
            //}
            //PrintBookTitle("Clean Code");

            #endregion
            //Question 05
            #region Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable int pages = 400; and print pages afterward. What do you expect to see, and why?
            //int pages = 400;
            //AddBonusPages(pages); => 400 not changed becouse (passing by value) the int is value type cant access to (ref) becouse this print the value   
            //Console.WriteLine(pages); => 400 print the value
            //void AddBonusPages(int page)
            //{

            //    page += 50;
            //}
            #endregion
            //Question 06
            #region Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to see, and why?
            // void ApplyDiscount(double[] price) {

            // price[0] -= 5;
            // }
            //double[] prices = { 25.5, 40.0 };
            // ApplyDiscount(prices);
            // Console.WriteLine(prices[0]);// => 20.5 Becouse the arr is ref type and the function can access to value in the heap and changed
            #endregion
            //Question 07
            #region Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref. Call it and print pages afterward. How is the result different from question 5
            // int  pages = 400;
            //void AddBonusPagesByRef(ref int page)
            //{
            //    page += 50;
            //}
            //AddBonusPagesByRef(ref pages);
            //Console.WriteLine(pages);
            #endregion
            #region Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices. afterward.
            //double[] price = { 25.5, 40.0 };

            //void ReplaceArray(ref double[] prices)
            //{
            //    prices = new double[]  { 10.0, 12.5, 15.0 };
            //}
            //ReplaceArray(ref price);
            //Console.WriteLine(price.Length);
            #endregion

            #region Write a method bool TryGetPrice(string title, out double price) that returns true and sets price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it2and print the price if foundWrite a method PrintBookInfo(string title, int pages = 300) where pages is optional.Callit once with only a title, and once passing both a title and pages.
            //bool TryGetPrice(string title, out double prices)
            //{
            //    if (title == "Clean Code")
            //    {
            //        prices = 25.5;
            //        return true;
            //    }

            //    prices = 0;
            //    return false;
            //}
            //TryGetPrice("Clean Code", out double price);
            //Console.WriteLine(price);
            #endregion
            #region Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call it once with only a title, and once passing both a title and pages.

            //void PrintBookInfo(string title, int pages = 300)
            //{
            //    Console.WriteLine($"the Book :{title} and pages: {pages}");
            //}
            //PrintBookInfo("Clear code");
            #endregion
            #region Write a method PrintBookInfo(string title, int pages = 300)where pages is optional.Call it once with only a title, and once passing both a title and pages.
            //void PrintBookInfo(string title, int pages = 300)
            //{
            //    Console.WriteLine($"the Book :{title} and pages: {pages}");
            //}
            //PrintBookInfo(pages:500 , title: "sql");
            #endregion
            #region 

            #endregion



        }

    }
}
