using System;

class Program
{
    static void Main()
    {
        try
        {
            User user = new User();

           
            user.Register("admin", "password123");
            Logger.Log("User registered");

            
            string encrypted = Encryption.Encrypt("Sensitive Data");
            Logger.Log("Data encrypted");

            string decrypted = Encryption.Decrypt(encrypted);
            Console.WriteLine("Decrypted Data: " + decrypted);

            if (user.Authenticate("password123"))
            {
                Console.WriteLine("Login Successful");
                Logger.Log("Login success");
            }
            else
            {
                Console.WriteLine("Login Failed");
                Logger.Log("Login failed");
            }
        }
        catch (Exception ex)
        {
            Logger.Log("Error: " + ex.Message);
            Console.WriteLine("Something went wrong.");
        }
    }
}