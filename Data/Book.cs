namespace Data
{
    public class Book
    {
        public Guid BookId { get; }
        public string BookName { get; private set; }
        public string Author { get; private set; }
        public string Title { get;  private set; }
        public string Description { get; private set; }

        public Book(Guid bookId, string bookName, string author, string title, string description)
        {
            if (bookId == Guid.Empty || bookName == null || author == null || title == null || description == null)
                throw new ArgumentNullException("Feild cannot be Empty !!!");
            BookId = bookId;
            BookName = bookName;
            Author = author;
            Title = title;
            Description = description;
        }


    }
}
