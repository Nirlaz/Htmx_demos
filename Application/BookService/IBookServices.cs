
using Domain;
using Models.Common;
using Models.CreateBookModel;
using Models.UpdateBookModel;

namespace Application.BookService
{
    public interface IBookServices
    {
        Task<List<Book>> GetBookList(CancellationToken cancellationToken = default);

        Task<BookResponseModel<string>> CreateBook(CreateBookRequestModel requestModel,CancellationToken cancellationToken = default);
        Task<BookResponseModel<Book>> UpdateBook(UpdateBookRequesModel requestModel,CancellationToken cancellationToken = default);
        Task<BookResponseModel<Book>> DeleteBook(string bookId,CancellationToken cancellationToken = default);
    }
}
