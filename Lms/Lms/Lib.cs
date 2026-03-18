using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lms
{
    

    public class Lib
    {
        public List<Book> Bks { get; set; } = new List<Book>();
        public List<Borrower> Usr { get; set; } = new List<Borrower>();

        public void Add(Book b) => Bks.Add(b);
        public void AddUser(Borrower u) => Usr.Add(u);

        public void Borrow(string id, string cid)
        {
            var bk = Bks.FirstOrDefault(x => x.ISBN == id && !x.IsBorrowed);
            var ur = Usr.FirstOrDefault(x => x.LibraryCardNumber == cid);
            if (bk != null && ur != null) ur.BorrowBook(bk);
        }

        public void Return(string id, string cid)
        {
            var bk = Bks.FirstOrDefault(x => x.ISBN == id);
            var ur = Usr.FirstOrDefault(x => x.LibraryCardNumber == cid);
            if (bk != null && ur != null && ur.BorrowedBooks.Contains(bk))
                ur.ReturnBook(bk);
        }

        public List<Book> ViewBks() => Bks;
        public List<Borrower> ViewUsr() => Usr;
    }
}
