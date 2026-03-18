using Lms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class LibTests
{
    [TestMethod]
    public void AddBook_ShouldAddBookToList()
    {
        var l = new Lib();
        var b = new Book { Title = "C#", Author = "Yesh", ISBN = "101" };

        l.Add(b);

        Assert.AreEqual(1, l.Bks.Count);
        Assert.AreEqual("C#", l.Bks[0].Title);
    }

    [TestMethod]
    public void AddUser_ShouldAddBorrowerToList()
    {
        var l = new Lib();
        var u = new Borrower { Name = "Ram", LibraryCardNumber = "001" };

        l.AddUser(u);

        Assert.AreEqual(1, l.Usr.Count);
        Assert.AreEqual("Ram", l.Usr[0].Name);
    }

    [TestMethod]
    public void Borrow_ShouldMarkBookAsBorrowed()
    {
        var l = new Lib();
        var b = new Book { Title = "C#", Author = "Yesh", ISBN = "101" };
        var u = new Borrower { Name = "Ram", LibraryCardNumber = "001" };

        l.Add(b);
        l.AddUser(u);
        l.Borrow("101", "001");

        Assert.IsTrue(b.IsBorrowed);
        Assert.AreEqual(1, u.BorrowedBooks.Count);
    }

    [TestMethod]
    public void Return_ShouldMarkBookAsAvailable()
    {
        var l = new Lib();
        var b = new Book { Title = "C#", Author = "Yesh", ISBN = "101" };
        var u = new Borrower { Name = "Ram", LibraryCardNumber = "001" };

        l.Add(b);
        l.AddUser(u);
        l.Borrow("101", "001");
        l.Return("101", "001");

        Assert.IsFalse(b.IsBorrowed);
        Assert.AreEqual(0, u.BorrowedBooks.Count);
    }
}