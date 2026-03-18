using App1;
using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using a=App2.Myfolder;
namespace ConsoleApp2
{
    internal class Program
    {

        
        static void Main(string[] args)
        {
            //Myclass c=new Myclass();
            //c.Mymethod();
            //a.Myclass c2=new a.Myclass();
            //c2.Mymethod();
            //Class_Ex e = new Class_Ex(4);
            //e.Exp();

            string s = "Hello";
            Console.WriteLine(s.Length);
            string s1 = "welcome";
            Console.WriteLine(s1.ToUpper());
            Console.WriteLine("DOTNET".ToLower());
            string s2 = "C#";
            Console.WriteLine(s+" "+s2);
            string s3 = "";
            bool isEmpty=string.IsNullOrEmpty(s3);
            Console.WriteLine(isEmpty);
            string s4 = "India";
            char ch = s4[0];
            Console.WriteLine(ch);
            ch=s4[4];
            Console.WriteLine(ch);
            Console.WriteLine("abc".Equals("ABC"));
            bool check = "Welcome to C#".Contains("C#");
            Console.WriteLine(check);
            Console.WriteLine(s.Trim());

            string a = "CSharp";
            char[] c=a.ToCharArray();

            Array.Reverse(c);
            string rev = new string(c);
            Console.WriteLine(rev);

            string a1 = "Education";
            int count = 0;
            for (int i = 0; i < a1.Length; i++)
            {
                char cha=char.ToUpper(a1[i]);
                if (cha == 'A' || cha == 'E' || cha == 'I' || cha == 'O' || cha == 'U')
                {
                    count++;
                }
            }
            Console.WriteLine(count);
            int cou = 0;

            for(int i = 0; i < s.Length; i++)
            {
                char op=char.ToUpper(s[i]);
                if (op >= 'A' && op <= 'Z' && op != 'A' && op != 'E' && op != 'I' && op != 'O' && op != 'U')
                {
                    cou++;
                }
               
            }
            Console.WriteLine(cou);

            string t = "madam";
            string re = "";
            for(int i = t.Length - 1; i >= 0; i--)
            {
                re = re + t[i];
            }
            if (re == t)
            {
                Console.WriteLine("Palindrome");

            }
            else
            {
                Console.WriteLine("NO");
            }
            string inp= "I love C Sharp";

            string[] word=inp.Split(' ');
            
            Console.WriteLine(word.Length);
            string inpt = "Full Stack Developer";
            Console.WriteLine(inpt.Replace(" ","_"));
            Console.WriteLine("programming".IndexOfAny(new char[] { 'g'}));
            string sp = "C sharp language";
            Console.WriteLine(sp.Replace(" ",""));
            string ip = "www.google.com";
            bool r = ip.StartsWith("www");
        Console.WriteLine(r);
            string ipt = "file.txt";
            bool o = ipt.EndsWith(".txt");
            Console.WriteLine(o);

            string p = "banana";
            Dictionary<char,int>d= new Dictionary<char,int>();
            foreach(char chr in p)
            {
                if (d.ContainsKey(chr))
                    d[chr]++;
                else
                    d[chr] = 1;
            }
            foreach(var rest in d)
            {
                Console.WriteLine(rest.Key+":"+rest.Value);
            }
            string pro = "programming";
            string result = "";
            for(int i = 0; i < pro.Length; i++)
            {
                bool isfound=false;
                for (int j = 0; j < i; j++)
                {
                    if (pro[i] == pro[j])
                    {
                        isfound = true;
                        break;
                    }
                }
                    if(!isfound)
                    {
                        result += pro[i];
                    }
                
               
            }
            Console.WriteLine(result);

            string sw = "swiss";
             
            Dictionary<char,int>f= new Dictionary<char,int>();  

            foreach (char v in sw)
            {
                if (f.ContainsKey(v))
                {
                    
                    f[v]++;
                    
                }
                else
                {
                    f[v] = 1;
                }
            }
            foreach(char v in sw)
            {
                if (f[v] == 1)
                {
                    Console.WriteLine(v);
                    break;
                }
            }
            
            string an = "silent";
            string na = "listen";

            
            
             
            
            }





        }
    }

namespace App1
{
    public class Myclass
    {

        public void Mymethod() { Console.WriteLine("This is APP1"); }
    }
}

namespace App2
{
    namespace Myfolder
    {
        public class Myclass
        {
            public void Mymethod() { Console.WriteLine("This is App2"); }
        }
    }
}
namespace App3
{
    public class Sample
    {
        public void Mymethod() { Console.WriteLine("Hello"); }
    }
    namespace Myfolder
    {
        public class Myclass
        {
            public void Mymethod() { Console.WriteLine("This is App2"); }
        }
    }

}