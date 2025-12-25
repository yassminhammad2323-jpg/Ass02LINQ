using  Ass02LINQ.Data;
namespace Ass02LINQ;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Xml.Schema;
using static Ass02LINQ.Data.ListGenerator;

internal class Program
{
    static void Main(string[] args)
    {

        #region LINQ - Element Operators
        ////LINQ - Element Operators
        ////1----------------------------------------

        //var result01 = ProductList.FirstOrDefault(P=>P.UnitsInStock==0);
        //    Console.WriteLine(result01);
        ////2------------------------------------------
        //var result02 = ProductList.FirstOrDefault(P => P.UnitPrice>1000, new Product());
        //Console.WriteLine(result02);
        ////3-----------------------------------
        //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //var result03 = Arr.Where(x=>x>5).ElementAtOrDefault(new Index(1,true));
        //Console.WriteLine(result03);

        #endregion
        #region LINQ - Aggregate Operators
        ////LINQ - Aggregate Operators
        ////1------------------------------------
        //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //var result01 = Arr.Count(x=>x %2 == 1);
        //Console.WriteLine(result01);
        ////2. Return a list of customers and how many orders each has.-

        //var result02 = ListGenerator.CustomerList!.Select(C=> new { C.CustomerID,C.CustomerName, OrdersCount=C.Orders.Count()  });
        //foreach (var item in result02)
        //{
        //    Console.WriteLine($"{item.CustomerID} - {item.CustomerName} : {item.OrdersCount} Orders");
        //}

        ////3-----------------------------------------

        //var result03 = ListGenerator.ProductList!.GroupBy(X=>X.Category).Select(p => new {Category=p.Key,ProductCount = p.Count() });


        //foreach (var item in result03)
        //{
        //    Console.WriteLine($"{item.Category} -  {item.ProductCount}");
        //}


        ////4--------------------------------------------------------------------

        //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //var result04 = Arr.Sum();
        //Console.WriteLine(result04);

        ////5--------------------------------------------
        //String[] words = { "dictionary_english.txt" };
        //var result05 = words.Sum(p => p.Length);
        //Console.WriteLine(result05);

        ////6------------------------------------------------------------------

        //String[] words01 = { "dictionary","_","english",".","txt" };

        //var result06 = words01.MinBy(p => p.Length);
        //var result00 = words01.Min(p => p.Length);

        //Console.WriteLine($"lengthe = {result00} , word is ({result06})");

        ////7--------------------------------------------------------
        //String[] words02 = { "dictionary", "_", "english", ".", "txt" };

        //var result07 = words02.MaxBy(p => p.Length);
        //var result11 = words02.Max(p => p.Length);

        //Console.WriteLine($"lengthe = {result11} , word is ({result07})");

        ////8--------------------------------------------------------------------
        //String[] words03 = { "dictionary", "_", "english", ".", "txt" };

        //var result08 = words03.Average(p => p.Length);

        //Console.WriteLine($"lengthe = {result08} ");

        // //9-------------------------------------------------------------------------
        //var result09 = ListGenerator.ProductList!.GroupBy(x => x.Category)
        //  .Select(a=> new { category = a.Key, total = a.Sum(u => u.UnitsInStock)});
        //foreach ( var i in result09)
        //Console.WriteLine(i);
        // //10--------------------------------------------------------------------------
        // var result10 = ListGenerator.ProductList!.GroupBy(x => x.Category)
        //          .Select(a => new { category = a.Key, total = a.Min(u => u.UnitsInStock) });
        //foreach (var i in result10)
        //  Console.WriteLine(i);
        //11----------------------------------------------------------
        //var result11 = from p in ListGenerator.ProductList!
        //               group p by p.Category into g

        //               let s = g.Min(p => p.UnitPrice)
        //               from p in g

        //               where p.UnitPrice == s
        //               select new {  p.ProductName,  s };
        //foreach (var i in result11)
        //    Console.WriteLine(i);

        ////12------------------------------------------------------------

        //var result12 = from p in ListGenerator.ProductList!
        //               group p by p.Category into g
        //               select new { Category=g.Key, max= g.Max(p => p.UnitPrice) };
        //foreach (var i in result12)
        //    Console.WriteLine(i);

        ////13---------------------------------------------------------

        //var result13 = from p in ListGenerator.ProductList!
        //               group p by p.Category into g

        //               let s = g.Max(p => p.UnitPrice)
        //                            from p in g

        //               where p.UnitPrice == s
        //               select new { p.ProductName, s };
        //foreach (var i in result13)
        //    Console.WriteLine(i);

        ////14---------------------------------------------------------
        //var result14 = from p in ListGenerator.ProductList!
        //               group p by p.Category into g
        //               select new { Category=g.Key, avg= g.Average(p => p.UnitPrice) };
        //foreach (var i in result14)
        //    Console.WriteLine(i);

        #endregion
        #region LINQ - Set Operators

        ////LINQ - Set Operators
        ////1--------------------------------------------
        //var result01 = ListGenerator.ProductList .Select( p=> p.Category ).Distinct();

        //foreach (var i in result01)
        //    Console.WriteLine(i);

        //2--------------------------------------------

        //var seq0 = Enumerable.Range(1, 10);
        //var seq 1 = Enumerable.Range(5, 10);
        // var result = seq0.Except(seq1);
        //foreach (var i in result)
        //{
        //   Console.WriteLine(i); 
        //}
        ////-----------------
        //var seq01 = ListGenerator.ProductList!.
        //    Select(p => p.ProductName![0]).
        //    Concat(ListGenerator.CustomerList!.
        //    Select(c => c.CustomerName![0])).Distinct();
        //foreach (var i in seq01)
        //{
        //    Console.WriteLine(i);
        //}

        ////3-------------------------------------------
        //var seq02 = ListGenerator.ProductList!.
        //    Select(p => p.ProductName![0]).
        //   Intersect(ListGenerator.CustomerList!.
        //    Select(c => c.CustomerName![0]));
        //foreach (var i in seq02)
        //{
        //    Console.WriteLine(i);
        //}
        ////4-------------------------------------------
        //var seq03 = ListGenerator.ProductList!.
        //   Select(p => p.ProductName![0]).
        //  Except(ListGenerator.CustomerList!.
        //   Select(c => c.CustomerName![0]));
        //foreach (var i in seq03)
        //{
        //    Console.WriteLine(i);
        //}
        // //5-------------------------------------------------

        // var seq04 = ListGenerator.ProductList!.
        // Select(p => p.ProductName!.Substring(p.ProductName.Length - 3)).
        //Except(ListGenerator.CustomerList!.
        // Select(c => c.CustomerName!.Substring(c.CustomerName!.Length - 3)));
        // foreach (var i in seq04)
        // {
        //     Console.WriteLine(i);
        // }

        #endregion

        #region LINQ - Partitioning Operators
        //// LINQ - Partitioning Operators
        // //1--------------------------------------------------
        // var A = ListGenerator.CustomerList!
        //     .Where(p => p.Region == "Washington").SelectMany(S=>S.Orders)
        //     .OrderBy(M=>M.OrderDate).Take(3);

        // //2----------------------------------------------------------
        // var B = ListGenerator.CustomerList!
        //            .Where(p => p.Region == "Washington").SelectMany(S => S.Orders)
        //            .OrderBy(M => M.OrderDate).Skip(2);
        ////3------------------------------------------------------
        //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //var c = numbers.TakeWhile((n, index) => n >= index).ToArray();
        //foreach (var i in c)
        //    Console.WriteLine(i);

        ////4-----------------------------------------------------
        //int[] numbers01 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

        //var d = numbers01.SkipWhile(n=> n%3!=0).ToArray();
        //foreach (var i in d)
        //    Console.WriteLine(i);

        ////5----------------------------------------------------
        //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        //var c = numbers.SkipWhile((n, index) => n >= index).ToArray();
        //foreach (var i in c)
        //   Console.WriteLine(i); 
        #endregion

        #region LINQ - Quantifiers

        //LINQ - Quantifiers
        ////1----------------------------------------------------
        //String[] words01 = { "dictionary","_","english",".","txt" };
        //var result01 = words01.Contains("ei");
        //Console.WriteLine(result01);
        ////2----------------------------------------------------
        //var result02 = ListGenerator.ProductList!.GroupBy(p => p.Category)
        //    .Where(a => a.Any(p => p.UnitsInStock == 0))
        //    .Select(a => new { Categry = a.Key, Product = a.ToList() });
        //foreach (var i in result02)
        //{
        //    Console.WriteLine($"Category: {i.Categry}");
        //    foreach (var x in i.Product)
        //        Console.WriteLine($"   {x.ProductName} - InStock: {x.UnitsInStock}");

        //}

        ////3----------------------------------------------------

        //var result03 = ListGenerator.ProductList!.GroupBy(p => p.Category)
        //  .Where(a => a.All(p => p.UnitsInStock > 0))
        //  .Select(a => new { Categry = a.Key, Product = a.ToList() });
        //foreach (var b in result03)
        //{
        //    Console.WriteLine($"Category: {b.Categry}");
        //    foreach (var y in b.Product)
        //        Console.WriteLine($"   {y.ProductName} - InStock: {y.UnitsInStock}");

        //} 
        #endregion

        #region Grouping Operators
        ////LINQ – Grouping Operators
        ////1---------------------------------------------------- 
        //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
        //var result01 = from p in numbers

        //               group p by p % 5;


        //foreach (var a in result01)
        //{ Console.WriteLine($"Number with a remainder of {a.Key} whene divided by 5 ");
        //    foreach (var n in a)
        //        Console.WriteLine(n);

        //}
        ////2--------------------------------------------------------------
        //string[] numbers2 =
        //{ "Use","dictionary","_","english",".","txt","for","Input" };
        //var groupedWords =
        //    numbers2.GroupBy(w => w[0]);

        //foreach (var group in groupedWords)
        //{
        //    Console.WriteLine($"Words that start with '{group.Key}':");
        //    foreach (var word in group)
        //    { Console.WriteLine(word);}
        //}


        //3------------------------------------
        String[] Arr = { "from", "salt", "earn", "last", "near", "form" };

        var reaulr03 = Arr.GroupBy(w => String.Concat(w.OrderBy(c => c)));
        foreach (var g in reaulr03)
        {
            Console.WriteLine("....");
            foreach (var w in g)
            { Console.WriteLine(w); }
        } 
        #endregion
    }
}

