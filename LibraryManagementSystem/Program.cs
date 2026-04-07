using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            Library library = new Library();
            Book book1 = new Book { Title = "C# Basics", Author = "John", ISBN = "111", IsAvailable = true };
            Book book2 = new Book { Title = "OOP Concepts", Author = "Mike", ISBN = "222", IsAvailable = true };

            library.AddBook(book1);
            library.AddBook(book2);
            Member member1 = new Member { Name = "Alice", MemberID = 1 };
            library.RegisterMember(member1);
            library.ShowAllBooks();

            member1.BorrowBook(book1);

            library.ShowAvailableBooks();

            member1.ReturnBook(book1);

            library.ShowAllBooks();
        }

    }
}
