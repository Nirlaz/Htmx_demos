using Application.BookService;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Models.CreateBookModel;
using Models.UpdateBookModel;

namespace Htmx_demos.Controllers
{


    public class BooksController : Controller
    {
        private readonly IBookServices _bookservice;

        public BooksController(IBookServices bookservice)
        {
            _bookservice = bookservice;
        }

        public async Task<IActionResult> Index()
        {
             return View();
        }

        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks()
        {
            var books = await _bookservice.GetBookList();
            return books;
        }

        [HttpPost]
        public async Task<ActionResult<List<Book>>> CreateBooks(CreateBookRequestModel requesModel , CancellationToken cancellationToken)
        {
            var res = await _bookservice.CreateBook(requesModel,cancellationToken);
            return res.IsSuccess ? Ok(res) : BadRequest(res);
        }

        [HttpPost]
        public async Task<ActionResult<List<Book>>> UpdateBook(UpdateBookRequesModel requesModel, CancellationToken cancellationToken)
        {
            var res = await _bookservice.UpdateBook(requesModel, cancellationToken);
            return res.IsSuccess ? Ok(res) : BadRequest(res);
        }

        [HttpPost]
        public async Task<ActionResult<List<Book>>> DeleteBook(string bookId, CancellationToken cancellationToken)
        {
            var res = await _bookservice.DeleteBook(bookId, cancellationToken);
            return res.IsSuccess ? Ok(res) : BadRequest(res);
        }
    }
}
