using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADVANCED_03
{
    public class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            if (B == null) 
                return "Book not found";
            return $" Title : {B.Title}";
        }

        public static string GetAuthors(Book B)
        {
            if (B == null)
                return "Book not found";
            string authors = string.Join(",", B.Authors);
            return $"Authors : {authors}";
        }

        public static string GetPrice(Book B)
        {
            if (B == null)
                return "Book not found";
            return $"Price : {B.Price}";

        }
    }

}
