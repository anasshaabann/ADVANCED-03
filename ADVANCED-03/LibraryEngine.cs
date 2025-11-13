using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADVANCED_03

{
    #region User Define Delegate
    public delegate string BookDelegate(Book book);

    #endregion

    #region Create User Define Delegate
    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> books, BookDelegate fPtr)
        {
            foreach (var book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }
    
    #endregion
    public static void ProcessBooksFunction(List<Book> books, Func<Book, string> fPtr)
        {
            foreach (var book in books)
            {
                Console.WriteLine(fPtr(book));
            }

        }
    
    }
}
