using Domain;
using Models.Common;
using Models.CreateBookModel;
using Models.UpdateBookModel;

namespace Application.BookService
{
    public class BookServices : IBookServices
    {
        private List<Book> _books { get; }
        public BookServices()
        {

            _books = new List<Book>()
            {
                new Book(){BookName = "Book One",  Author = "Author One",  Title = "Title One",  Description = "Description One"},
                new Book(){BookName = "Book Two",  Author = "Author Two",  Title = "Title Two",  Description = "Description Two"},
                new Book(){BookName = "Book Three",Author = "Author Three",Title = "Title Three",Description = "Description Three"},
                new Book(){BookName = "Book Four", Author = "Author Four", Title = "Title Four", Description = "Description Four"},
                new Book(){BookName = "Book Five", Author = "Author Five", Title = "Title Five", Description = "Description Five"},
            };
        }
        public async Task<List<Book>> GetBookList(CancellationToken cancellationToken)
        {
            return _books;
        }

        public Task<BookResponseModel<string>> CreateBook(CreateBookRequestModel requestModel, CancellationToken cancellationToken = default)
        {
            try
            {
                var request = new Book() { BookName = requestModel.BookName, Author = requestModel.Author, Title = requestModel.Title, Description = requestModel.Description };

                _books.Add(request);
                return Task.FromResult(new BookResponseModel<string>
                {
                    IsSuccess = true,
                    StatusCode = "200",
                    Message = null,
                    Data = "Book created successfully"
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(new BookResponseModel<string>
                {
                    IsSuccess = false,
                    StatusCode = "500",
                    Message = ex.Message,
                    Data = null
                });

            }
        }
        public async Task<BookResponseModel<Book>> UpdateBook(UpdateBookRequesModel requestModel, CancellationToken cancellationToken = default)
        {
            try
            {


                var book = _books.Find(b => b.BookId.ToString() == requestModel.BookId);
                if (book == null)
                {
                    return new BookResponseModel<Book>
                    {
                        IsSuccess = false,
                        StatusCode = "404",
                        Message = "Book not found",
                        Data = null
                    };
                }

                book.Author = requestModel.Author ?? book.Author;
                book.BookName = requestModel.BookName ?? book.BookName;
                book.Title = requestModel.Title ?? book.Title;
                book.Description = requestModel.Description ?? book.Description;


                return new BookResponseModel<Book>
                {
                    IsSuccess = true,
                    StatusCode = "200",
                    Message = "Book Update Succesfull",
                    Data = book
                };
            }
            catch (Exception ex)
            {
                return new BookResponseModel<Book>
                {
                    IsSuccess = false,
                    StatusCode = "500",
                    Message = ex.Message,
                    Data = null
                };

            }
        }

        public async Task<BookResponseModel<Book>> DeleteBook(string BookId, CancellationToken cancellationToken = default)
        {
            try
            {


                var book = _books.Find(b => b.BookId.ToString() == BookId);
                if (book == null)
                {
                    return new BookResponseModel<Book>
                    {
                        IsSuccess = false,
                        StatusCode = "404",
                        Message = "Book not found",
                        Data = null
                    };
                }

                _books.Remove(book);


                return new BookResponseModel<Book>
                {
                    IsSuccess = true,
                    StatusCode = "200",
                    Message = "Book Delete Successfull",
                    Data = book
                };
            }
            catch (Exception ex)
            {
                return new BookResponseModel<Book>
                {
                    IsSuccess = false,
                    StatusCode = "500",
                    Message = ex.Message,
                    Data = null
                };

            }
        }
    }
}
