using System;
using System.Collections.Generic;

namespace LibraryManagementSystem
{
    internal class Library
    {
        public List<Book> Books = new List<Book>();
        public List<Member> Members = new List<Member>();

        public void AddBook(Book book)
        {
            Books.Add(book);
        }

        public void RegisterMember(Member member)
        {
            Members.Add(member);
        }

        public void ShowAllBooks()
        {
            foreach (var book in Books)
            {
                book.DisplayInfo();
            }
        }

        public void ShowAvailableBooks()
        {
            foreach (var book in Books)
            {
                if (book.IsAvailable)
                {
                    book.DisplayInfo();
                }
            }
        }
    }
}