
using Microsoft.EntityFrameworkCore;
using System;
using Task_hw.Models;
using static System.Reflection.Metadata.BlobBuilder;

class Program
{
    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    static bool IsPalindrome(int number)
    {
        var stringNumber = number.ToString();
        var revese = new string(stringNumber.Reverse().ToArray());
        if (stringNumber == revese)
            return true;
        else
            return false;
    }
    static void Main(string[] args)
    {
        ////1. int qebul eden funskiya yazin, Cutolub olmadigini geriye qaytarsin
        Console.WriteLine("\nint qebul eden funskiya yazin, Cutolub olmadigini geriye qaytarsin\n");
        Console.WriteLine("| Eded daxil edin");
        int num;
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out num))
                break;
            else
                Console.WriteLine("! Wrong input");
        }
        var task1 = new Task<bool>(() => IsEven(num));
        task1.Start();
        bool isEven = task1.Result;
        if (isEven)
            Console.WriteLine($" ~ {num} cüt ededdir");
        else
            Console.WriteLine($" ~ {num} cüt eded deyil");

        //2. Ededin polindrom olmasini yoxlayan funksiya
        Console.WriteLine("Ededin polindrom olmasini yoxlayan funksiya\n");
        Console.WriteLine("| Eded daxil edin");
        int number;
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out number))
                break;
            else
                Console.WriteLine("! Wrong input");
        }
        var task2 = Task.Run(() =>
            IsPalindrome(number)
        );
        var isPalindrome = task2.Result;
        if (isPalindrome)
            Console.WriteLine($" ~ {number} palindromdur");
        else
            Console.WriteLine($" ~ {number} palindrom deyil");


        ///////////////////////////////////////////////////////////////////////////////////
        ////  3.Library DB - den Authorlari geri qaytaran Funksiya yazin Task ile
        Console.WriteLine("\nLibrary DB - den Authorlari geri qaytaran Funksiya yazin Task ile\n");
        using var libraryContext = new LibraryContext();

        var task3 = Task.Run(() =>
        {
            foreach (var authors in libraryContext.AuthorsLibraries)
            {
                Console.WriteLine($" Author's name: {authors.FirstName,-20} Author's surname {authors.LastName}");
            }
        });

        task3.Wait();
        Console.ReadKey();


        //// 4.Library DB - de Authorlari Firstname-i deyisdirmek ucun Funksiya yazin
        Console.WriteLine("\nLibrary DB - de Authorlari Firstname-i deyisdirmek ucun Funksiya yazin\n");
        var task4 = Task.Run(() =>
        {
            foreach (var authors in libraryContext.AuthorsLibraries)
            {
                Console.WriteLine($"Id {authors.Id} Author's name: {authors.FirstName,-20} Author's surname {authors.LastName}");
            }
            int id;
            AuthorsLibrary author;
            while (true)
            {
                Console.Write("Enter the ID of the author you want to change: ");
                if (int.TryParse(Console.ReadLine(), out id))
                {
                    author = libraryContext.AuthorsLibraries.FirstOrDefault(a => a.Id.ToString() == id.ToString());
                    if (author != null)
                        break;
                    else
                        Console.WriteLine("Author not found. Try again.");
                }
                else
                    Console.WriteLine(" wrong input");
            }

            Console.WriteLine($"Old name: {author.FirstName}");
            Console.Write("New name: ");
            var newName = Console.ReadLine();

            author.FirstName = newName;
            libraryContext.SaveChanges();
            Console.WriteLine("Author name updated successfully!");

        });
        task4.Wait();

        Console.ReadKey();

        //5. Library DB-den Authorlari Categoriyasi ile bir yerde geri qaytaran funksiya yazin

        Console.WriteLine("\nLibrary DB-den Authorlari Categoriyasi ile bir yerde geri qaytaran funksiya yazin\n");
        var authorsWithCategory = (from author in libraryContext.AuthorsLibraries
                                   from book in author.BooksLibraries
                                   join category in libraryContext.CategoriesLibraries
                                   on book.IdCategory equals category.Id
                                   select new
                                   {
                                       book.Name,
                                       author.FirstName,
                                       author.LastName,
                                       CategoryName = category.Name
                                   }).ToList();

        var task5 = Task.Factory.StartNew(() =>
        {
            foreach (var author in authorsWithCategory)
            {
                Console.WriteLine($"Author: {author.FirstName} {author.LastName} - Category: {author.CategoryName}");
            }
        });

        Console.ReadKey();

        //6.Library DB - den Books ve Categoriyalari geri qaytaran funskiya yazin
        Console.WriteLine("\nLibrary DB - den Books ve Categoriyalari geri qaytaran funskiya yazin\n");
        var task6 = Task.Factory.StartNew(() =>
        {
            foreach (var book in authorsWithCategory)
            {
                Console.WriteLine($"Book: {book.Name,-50}  Category: {book.CategoryName}");
            }
        });
        Console.ReadKey();
    }
}
