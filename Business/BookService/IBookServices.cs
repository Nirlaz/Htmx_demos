
using Data;

namespace Business.BookService
{
    public interface IBookServices
    {
        Task<List<Book>> GetBookList();
    }
}
