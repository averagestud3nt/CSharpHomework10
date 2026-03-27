using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ConsoleApp1
{
    
    internal class ClassWorkWork12
    {
        // # 1 & 3
        //static void CreateObject()
        //{
        //    BookPiece[] piece1 = new BookPiece[1];
        //    for (int i = 0; i < 1; i++)
        //    {
        //        piece1[i] = new BookPiece();
        //    }
        //}

        // # 2 & 3
        //static void CreateObject()
        //{
        //    Shop[] piece1 = new Shop[1];
        //    for (int i = 0; i < 1; i++)
        //    {
        //        piece1[i] = new Shop("nan","nan",new ShoeStore());
        //    }
        //}

        static void Main(string[] args)
        {
            // # 1 & 3

            //CreateObject();

            //GC.Collect();
            //GC.WaitForPendingFinalizers();

            // # 2 & 3
            //Shop shop1 = new Shop("Michel Food", "street 13 lech", new FoodStore());

            //Console.WriteLine(shop1.Name + ", " + shop1.Adress);
            //shop1.Type.ShowType();

            //Shop shop2 = new Shop("Joly Hardware", "street 20 pol", new HardwareStore());

            //Console.WriteLine(shop2.Name + ", " + shop2.Adress);
            //shop2.Type.ShowType();

            //Shop shop3 = new Shop("Pomek Clothing", "street 25 ok", new ClothingStore());

            //Console.WriteLine(shop3.Name + ", " + shop3.Adress);
            //shop3.Type.ShowType();

            //Shop shop4 = new Shop("Sergey Shoe", "street 9 brr", new ShoeStore());

            //Console.WriteLine(shop4.Name + ", " + shop4.Adress);
            //shop4.Type.ShowType();

            //CreateObject();

            //GC.Collect();
            //GC.WaitForPendingFinalizers();

            //shop1.Dispose();
            //shop2.Dispose();
            //shop3.Dispose();
            //shop4.Dispose();

            // # 4

            //Stopwatch stopwatch1 = new Stopwatch();

            //MemoryAllocator<int> memoryAllocator = new MemoryAllocator<int>();
            ////memoryAllocator.createArray();
            ////memoryAllocator.Test1();
            ////memoryAllocator.Test2();
            //memoryAllocator.Test3();

            //stopwatch1.Start();
            //Console.WriteLine(GC.GetGeneration(memoryAllocator.Array));
            //Console.WriteLine(GC.GetGeneration(memoryAllocator));
            //stopwatch1.Stop();
            //TimeSpan ts1 = stopwatch1.Elapsed;
            //Console.WriteLine(ts1);

            //Console.WriteLine();
            //GC.Collect();

            //stopwatch1.Restart();
            //stopwatch1.Start();
            //Console.WriteLine(GC.GetGeneration(memoryAllocator.Array));
            //Console.WriteLine(GC.GetGeneration(memoryAllocator));
            //stopwatch1.Stop();
            //ts1 = stopwatch1.Elapsed;
            //Console.WriteLine(ts1);

        }
    }

    // # 1 & 3
    //class BookPiece : IDisposable
    //{
    //    string m_pieceName;
    //    string m_authorFullName;
    //    string m_genre;
    //    int m_yearOfRelease;

    //    public BookPiece() : this("nan", "nan", "nan", 0) { }
    //    public BookPiece(string pieceName, string authorFullName, string genre, int yearOfRelease)
    //    {
    //        m_pieceName = pieceName;
    //        m_authorFullName = authorFullName;
    //        m_genre = genre;
    //        m_yearOfRelease = yearOfRelease;
    //    }

    //    ~BookPiece()
    //    {
    //        Console.WriteLine($"Deleted book with Finalizer - Name: {m_pieceName}" +
    //            $", Author: {m_authorFullName}" +
    //            $", Genre: {m_genre}" +
    //            $", Year of Release: {m_yearOfRelease}");
    //    }

    //    public void Dispose()
    //    {
    //        Console.WriteLine($"Deleted book with Dispose - Name: {m_pieceName}" +
    //            $", Author: {m_authorFullName}" +
    //            $", Genre: {m_genre}" +
    //            $", Year of Release: {m_yearOfRelease}");
    //    }

    //    void ShowInfo()
    //    {
    //        Console.WriteLine($"Name: {m_pieceName}" +
    //            $", Author: {m_authorFullName}" +
    //            $", Genre: {m_genre}" +
    //            $", Year of Release: {m_yearOfRelease}");
    //    }


    //}

    // # 2 & 3
    //interface IShopType
    //{
    //    void ShowType();
    //}

    //struct FoodStore : IShopType
    //{
    //    public void ShowType()
    //    {
    //        Console.WriteLine("Food Store");
    //    }
    //}

    //struct HardwareStore : IShopType
    //{
    //    public void ShowType()
    //    {
    //        Console.WriteLine("Hardware Store");
    //    }
    //}

    //struct ClothingStore : IShopType
    //{
    //    public void ShowType()
    //    {
    //        Console.WriteLine("Clothing Store");
    //    }
    //}

    //struct ShoeStore : IShopType
    //{
    //    public void ShowType()
    //    {
    //        Console.WriteLine("Shoe Store");
    //    }
    //}


    //class Shop : IDisposable
    //{
    //    public string? Name;
    //    public string? Adress;
    //    public IShopType? Type;

    //    public Shop(string name, string adress, IShopType type)
    //    {
    //        Name = name;
    //        Adress = adress;
    //        Type = type;
    //    }

    //    ~Shop()
    //    {
    //        Console.WriteLine("Disposed of " + Name + ", " + Adress + " Using Finalize");
    //    }

    //    public void Dispose()
    //    {
    //        Console.WriteLine("Disposed of " + Name + ", " + Adress + " Using Dispose");
    //    }
    //}

    // # 4

    //public class MemoryAllocator<T> : IDisposable
    //{
    //    public T[] Array;
    //    public void createArray()
    //    {
    //        Array = new T[1000000];
    //    }
    //    public void Test1()
    //    {
    //        Array = new T[10];
    //    }
    //    public void Test2()
    //    {
    //        Array = new T[9999999];
    //    }
    //    public void Test3()
    //    {
    //        Array = new T[2500];
    //    }

    //    ~MemoryAllocator()
    //    {
    //        Console.WriteLine("Finalized Array");

    //    }

    //    public void Dispose()
    //    {
    //        Console.WriteLine("Disposed of Array");
    //    }
    //}
}
