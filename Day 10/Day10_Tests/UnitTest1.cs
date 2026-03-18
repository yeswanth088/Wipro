using NUnit.Framework;

[TestFixture]
public class Day10_Tests
{
    [Test]
    public void Register_And_Login_Should_Work()
    {
        User user = new User();
        user.Register("test", "123");

        Assert.IsTrue(user.Authenticate("123"));
        Assert.IsFalse(user.Authenticate("wrong"));
    }

    [Test]
    public void Encryption_And_Decryption_Should_Work()
    {
        string text = "Hello";
        string encrypted = Encryption.Encrypt(text);
        string decrypted = Encryption.Decrypt(encrypted);

        Assert.AreEqual(text, decrypted);
    }
}