namespace Domain
{
    public class Book
    {
        public Guid BookId { get; } = Guid.NewGuid();
        public string BookName { get;  set; }
        public string Author { get;  set; }
        public string Title { get;   set; }
        public string Description { get;  set; }


    }
}
