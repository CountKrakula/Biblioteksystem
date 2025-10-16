using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteksystem
{
    internal class Borrower
    {
        public string Name { get; set; }
        public List<Book> BorrowedBooks { get; set; }

    }
}
