namespace ADVANCED_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
            {
                new Book("1" , "C#" , new [] {"anas" , "mashout" , "shaaban"}, DateTime.Now, 150),
                new Book("2" , "OPP" , new [] {"ahmed" , "mohamed" , "seliem"}, DateTime.Now, 200),
                new Book("3" , "Advanced C#" , new [] {"mohamed" , "sead" , "elgazaly"}, DateTime.Now, 250)
            };

            BookDelegate title = BookFunctions.GetTitle;
            BookDelegate author = BookFunctions.GetAuthors;
            BookDelegate Price = BookFunctions.GetPrice;

            LibraryEngine.ProcessBooks(books, title);
          //  LibraryEngine.ProcessBooks(books, author);
          //  LibraryEngine.ProcessBooks(books, Price);

        }
    }
}
