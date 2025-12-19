using Business.BookService;
using Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.BookService
{
    public class BookServices : IBookServices
    {
        private  List<Book> _books { get;  }
        public BookServices() {

            _books = new List<Book>()
            {
                new Book(Guid.NewGuid(),"Book One","Author One","Title One","Description One"),
                new Book(Guid.NewGuid(),"Book Two","Author Two","Title Two","Description Two"),
                new Book(Guid.NewGuid(),"Book Three","Author Three","Title Three","Description Three"),
                new Book(Guid.NewGuid(),"Book Four","Author Four","Title Four","Description Four"),
                new Book(Guid.NewGuid(),"Book Five","Author Five","Title Five","Description Five"),
            };
        }
        public async Task<List<Book>> GetBookList()
        {
            return _books;
        }
    }
}
