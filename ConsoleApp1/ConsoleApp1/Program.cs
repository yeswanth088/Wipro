using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.bl.mathfunc;
using ConsoleApp1.bl.mathfunc.Generic_classes;
using System.IO;
using System.Runtime.CompilerServices;
using System.Collections;
using System.Threading;
using static ConsoleApp1.Class_Ex;
using ConsoleApp1.bl.mathfunc.Generic_classes.Cat;
using ConsoleApp1.bl.mathfunc.Generic_classes.CRUD;
using System.Diagnostics;
using ConsoleApp1.bl.mathfunc.Generic_classes.exceptions;
using System.Security.Policy;
using ConsoleApp1.bl.mathfunc.Generic_classes.Events;
using Publisher = ConsoleApp1.bl.mathfunc.Generic_classes.Events.Publisher;
namespace ConsoleApp1
{
    public class Tot
    {
        public void sum(int a, int b)
        {
            Console.WriteLine(a+ b);
        }
    }
    public class Class_Ex
    {
        public Class_Ex(int x)
        {
            x = x + 5;
            Console.WriteLine(x);
        }
        public Class_Ex(string x)
        {
            Console.WriteLine(x); 
        }
        public void Exp()
        {
            Console.WriteLine("Constructor overloading");
        }
        public void Exp1(float y)
        {
            Console.WriteLine(y);
        }

        public void Exp1(int y)
        {
            Console.WriteLine("Method overloading");
        }

        public delegate void Mydelegate(int x);
    }
    internal class Program
    {
       private const int V = 2;

        static void Main(string[] args)
        {
            //**********************************************************************\\
            /*  Tot t = new Tot();
              t.sum(10, 5);
              float x = -10.25f;
              double vi = Math.Round(x, 1);
              double y = Math.Truncate(x);
              Console.WriteLine(y);
              Console.WriteLine(vi);  */
            //***********************************************************************\\
            //Art op = new Art();
            ;
            /*Console.WriteLine(v);
            if (v > 10 && v < 50)
            {
                Console.WriteLine("The amount is negligable");
            }
            else if (v > 50 || v < -500)
            {
                Console.WriteLine("cros check");
            } 

            */
            //***********************************************************************************************\\
            /*int x=int.Parse(Console.ReadLine());
            int y=int.Parse(Console.ReadLine());
            Console.WriteLine(op.Calc(x,y));
            */
            //*************************************************************************************************\\
            // Practice p=new Practice();
            //p.Agecheck(15);
            //string article = "what a dumb idiot u are and how long are u going to take it.";

            //bool check = article.Contains("idiot");

            //Console.WriteLine(check);
            //*****************************************************************************************************\\
            //Art op = new Art();
            //int x = int.Parse(Console.ReadLine());
            //int y = int.Parse(Console.ReadLine());
            //Console.WriteLine(op.Calc(ref x, y));
            //Console.WriteLine(x);
            //**********************************************************************************************************\\
            //Console.Write("Enter age: ");
            //try { 

            //byte age = byte.Parse(Console.ReadLine());

            //if (age < 10)
            //    Console.WriteLine("Hey budda");
            //else
            //    Console.WriteLine("hey man");
            //}
            //catch
            //{
            //    Console.WriteLine("Enter valid age");
            //}
            //***************************************************************************************************************************\\
            // Exercise e=new Exercise();
            //int[] q = e.Mat(5);
            //************************************************************************************************************************\\
            //int z = 0;
            //int q = e.Mat(5, out z);
            //Console.WriteLine(z);
            //Console.WriteLine(q);
            //****************************************************************************************************************888\\
            //Class_Ex e=new Class_Ex(5);
            //  Class_Ex y = new Class_Ex("Yeswanth");
            //  y.Exp();
            //  y.Exp1(1.6f);
            //************************************************************************************************************\\
            //Console.Write("Enter Your Choice: ");
            //int ch = int.Parse(Console.ReadLine());
            //switch (ch)
            //{
            //    case 1:
            //        Console.WriteLine("Fan of Jr.NTR");
            //        break;
            //    case 2: Console.WriteLine("Fan of NBK");
            //        break;
            //        case 3: Console.WriteLine("Fan of Sr.NTR");
            //        break;
            //    case 4: Console.WriteLine("Fan of Nandamuri");
            //        break;
            //}
            //string article = "what a dumb idiot u are and how long are u going to take it.";
            //string[] ban = { "idiot", "dumb","hello" };
            //bool check = true;
            //string st = "Accepted";
            //while (check)
            //{

            //        bool isfound = article.Contains(ban[1]);
            //        if (isfound)
            //        {
            //            st = "Rejected";
            //            check = false;
            //        }


            //   check=false;
            //}

            //Console.WriteLine(st);

            //foreach(string s in ban)
            //{
            //    Console.WriteLine(s);
            //}

            //int n = int.Parse(Console.ReadLine());
            //for(int i = 0; i < n; i += 2)
            //{
            //    Console.Write(i+" "+);
            //}
            //for(int i=1;i<n;i+=2)
            //{
            //    Console.Write(i+" ");
            //}

            //Class_Ex e = new Class_Ex(10);
            //e.Exp();
            //Class2 c = new Class2(2,"Yeswanth");
            //Class3 q= new Class3();

            //Area a = new Area(23,10);
            //a.Cal();
            //    string article = "Hi i am yeswanth vidavaluru nice to meet you";
            //    Console.WriteLine(article.Length);
            //    Console.WriteLine(article.ToLower());
            //    string a = "Hello World";
            //    Console.WriteLine(a.ToUpper());
            //    Console.WriteLine(a.Substring(1, 6));
            //    Console.WriteLine(article.Contains("yeswanth"));
            //    Console.WriteLine(article.IndexOf("yeswanth"));
            //    Console.WriteLine(article.Replace("vidavaluru", "Vidavaluru"));
            //    string art = "   HelloWorld To The    ";
            //    Console.WriteLine(art.Trim());
            //    string[] ar = "Yeswanth,Vidavaluru,Kumar".Split(',');
            //    foreach(string s in ar)
            //    {
            //        Console.WriteLine(s);
            //    }
            //    Console.WriteLine(a.StartsWith("Hello"));

            //Console.WriteLine(a.EndsWith("Hello"));
            //    string[] z = { "A", "b", "c", "D" };
            //    Console.WriteLine(string.Join(",",z));
            //    byte age = 22;
            //    string name = "Yeswanth Vidavaluru";
            //    String sen = string.Format("Hi my name is {0} and iam {1} years of age", name, age);
            //    Console.WriteLine(sen);
            //    string txt = "1123";
            //    Console.WriteLine(txt.PadLeft(5,'x'));
            //    Console.WriteLine(txt.PadRight(5,'y'));
            //    Console.WriteLine(a.Equals(art));
            //    Console.WriteLine(name[2]);
            //    string ch = "     ";
            //    Console.WriteLine(string.IsNullOrEmpty(ch));
            //    Console.WriteLine(string.IsNullOrWhiteSpace(ch));
            //    Console.WriteLine(string.Compare("Apple", "PineApple"));
            //    Console.WriteLine("Apple".CompareTo("apple"));
            //    Console.WriteLine(string.CompareOrdinal("a", "A"));
            //    Console.WriteLine(a.Remove(1,4));
            //    Console.WriteLine(a.Insert(1,"ello"));
            //    Console.WriteLine(string.Concat(a," ",name));
            //    object obj = 123;
            //    String t = obj.ToString();
            //    Console.WriteLine(t);
            //    Console.WriteLine(name.LastIndexOf("Vid"));
            //    Console.WriteLine(name.IndexOfAny(new char[] {'i','z'}));
            //    Console.WriteLine(name.LastIndexOfAny(new char[] { 'y' }));
            //    char[] arr = "Hello".ToCharArray();

            //    foreach (char c in arr)
            //    {
            //        Console.WriteLine(c);
            //    }

            //    string s1 = "yesw\u0301";
            //    string s2 = s1.Normalize();
            //    Console.WriteLine(s2);


            //Inheritance i = new Hyundai();
            //i.Dis();
            //i.Spec();
            //i = new Nexa();
            //i.Dis();
            //i.Spec(); 


            //Stack<int> s = new Stack<int>();
            //s.Push(1);
            //s.Push(2);
            //s.Push(3);
            //s.Push(4);
            //Console.WriteLine(s.Peek());
            //Console.WriteLine(s.Pop());
            //Console.WriteLine(s.Pop());

            //Queue<string>st=new Queue<string>();
            //st.Enqueue("a");
            //st.Enqueue("b");
            //Console.WriteLine(st.Peek());
            //st.Dequeue();
            //Console.WriteLine(st.Peek());

            //Gen<string> g = new Gen<string>();
            //g.Meth("email");

            // Gen_2 g=new Gen_2();
            //g.Meth("email");

            // List<string>s =new List<string>();
            // s.Add("India");
            // s.Add("Usa");
            // s.Add("China");
            // s.Add("Brazil");

            // //foreach(string ss in s)
            // //{
            // //    Console.WriteLine(ss);
            // //}
            // s.Remove("Usa");
            // s.RemoveAt(1);

            // s.RemoveAll(e=>e.Equals("China"));
            //// s.RemoveAt(2);
            // foreach (string ss in s)
            // {
            //     Console.WriteLine(ss); 
            // }

            //Dictionary<int, string> d = new Dictionary<int, string>();

            //d.Add(1, "India");
            //d.Add(2, "Usa");
            //d.Add(3, "China");

            //foreach(var k in d)
            //{
            //    Console.WriteLine(k.Key+" "+k.Value);
            //}
            //d.Remove(1);
            //d.Clear();

            //List<Doctor> doc=new List<Doctor>();
            //Doctor d=new Doctor();
            //d.id = 1;
            //d.name = "yeswanth";
            //d.special = "Cardio";
            //d.phone = "8008799770";

            //Doctor d2=new Doctor();
            //d2.id = 2;
            //d2.name = "Vidavaluru";
            //d2.special = "Radiology";
            //d2.phone = "8008799770";

            //doc.Add(d);
            //doc.Add(d2);

            //foreach(Doctor dd in doc)
            //{
            //    Console.WriteLine($"ID: {dd.id} |||  Name: {dd.name}  ||| {dd.special}   |||  {dd.phone}");
            //}

            //List<Doctor> doc = new List<Doctor>();
            //Doctor d = DoctorCrud.AddDoctor();
            ////doc.Add(d);
            ////foreach (Doctor dd in doc)
            ////{
            ////    Console.WriteLine($"ID: {d.id} |||  Name: {d.name}  ||| {d.special}");
            ////}
            //Dictionary<int, Doctor> dr = new Dictionary<int, Doctor>();
            //dr.Add(d.id, d);


            //foreach(KeyValuePair<int,Doctor> k in dr)
            //{
            //    Console.WriteLine($"ID: {k.Key}, Name: {k.Value.name}, Specialization: {k.Value.special}");
            //}

            //Encap e = new Encap("Single");
            //Console.WriteLine(e.Stat());

            //string path = "example.txt";
            //string[] line = { "This is me", "This is also mee" };

            //try
            //{
            //    File.WriteAllLines(path, line);

            //        Console.WriteLine("Lines Added");

            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("Error"+e.Message);
            //} 

            //string path = "example.txt";
            //string line = "Yeswanth venkata kumar vidavaluru";

            //try
            //{
            //    File.AppendAllText(path, line+Environment.NewLine);

            //    Console.WriteLine("Lines Added");

            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("Error" + e.Message);
            //}

            //string path = "example.txt";
            //string[] line = { "This is me", "This is also mee" };

            //try
            //{
            //    string con = File.ReadAllText("example.txt");


            //    Console.WriteLine(con);

            //}
            //catch(FileNotFoundException f)
            //{
            //    Console.WriteLine("{path} not found"+f.Message);
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("Error" + e.Message);
            //}
            //Hashtable h=new Hashtable();

            //h.Add(1, "India");
            //h.Add(3, "china");
            //h.Add(2, "Usa");
            //foreach (DictionaryEntry d in h)
            //{
            //    Console.WriteLine(d.Key+" "+d.Value)    ;
            //}

            //SortedList<int,string> s=new SortedList<int, string>();
            //s.Add(3, "China");
            //s.Add(1, "India");
            //s.Add(2, "USa");
            //foreach(KeyValuePair<int,string> k in s)
            //{
            //    Console.WriteLine(k.Key+" "+k.Value) ;
            //}
            //Ex_Thread e= new Ex_Thread();

            //Thread t = new Thread(e.Even);
            //Thread t1 = new Thread(e.Odd);
            //t.Start();
            //Thread.Sleep(1000);
            //t1.Start();

            //Ex_Delicate d=new Ex_Delicate();

            //List<int>results=new List<int>();
            //Func<int, int> f = d.sq;
            //f += d.dob;
            //Console.WriteLine(f(10));

            //Action<int> a = d.cube;
            //a += d.quad;

            //var inclist = a.GetInvocationList().Cast<Action<int>>();

            //foreach (var i in inclist)
            //{
            //    i(10);
            //}

            //Predicate<int> p = d.Eligible;
            //bool check = p(89);
            //string msg = check == true ? "Accepted" : "Rejected";
            //Console.WriteLine(msg);

            //Mydelegate m = new Mydelegate(d.Mymethod);
            //m(10);

            // CategoryCRUD cc=new CategoryCRUD();

            //// Category c = new Category();

            // //Console.Write("Enter the value: ");
            // //c.Name=Console.ReadLine();  

            // //cc.Addcat(c);
            // //Console.WriteLine("Enter id : ");
            // //c.Id=int.Parse(Console.ReadLine());
            // ////Console.WriteLine("Enter NAme: ");
            // ////c.Name = Console.ReadLine();

            // //cc.Deletecat(c);

            // List<Category> l = cc.Readcat();

            // foreach (Category cd in l)
            // {
            //     Console.WriteLine(cd.Id + " " + cd.Name);
            // }
            //Console.WriteLine("1. Add");
            //Console.WriteLine("2.Update");
            //Console.WriteLine("3.Delete");
            //Console.WriteLine("4.Get Info");
            //Console.WriteLine("5. Exit");
            //Console.WriteLine("*********************************************************************************");


            //bool check = true;
            //while (check)
            //{
            //    Product p = new Product();
            //    ProductCrud pc=new ProductCrud();
            //    Console.Write("Enter option: ");
            //    int ch = int.Parse(Console.ReadLine());

            //    switch (ch)
            //    {
            //        case 1: Console.Write("Enter product name: ");
            //            p.Pname=Console.ReadLine(); 
            //            Console.Write("Enter id: ");
            //                p.Catagid=int.Parse(Console.ReadLine()) ;
            //            Console.WriteLine(pc.AddP(p));

            //            break;
            //        case 2: Console.Write("Enter name : ");
            //            p.Pname=Console.ReadLine() ;
            //            Console.Write("Enter Category id: ");
            //            p.Catagid=int.Parse(Console.ReadLine()) ;
            //            Console.Write("Enter Product id: ");
            //            p.Pid = int.Parse(Console.ReadLine());

            //            Console.WriteLine(pc.UpdateP(p));

            //            break;
            //        case 3 : Console.WriteLine("Enter Product id: ");
            //            p.Pid=int.Parse(Console.ReadLine()) ;
            //            Console.WriteLine(pc.DeleteP(p));
            //            break;

            //            case 4 : Console.WriteLine("The info contains");
            //            List<Product> l= pc.GetP();   
            //            foreach(Product pr in l)
            //            {
            //                Console.WriteLine($"{pr.Pid}\t\t{pr.Pname}\t\t{pr.Catagid}");
            //            }
            //            break;

            //        case 5:
            //            check = false;
            //            break;

            //    }
            //}

            //var Det = ( age: 22,name: "Yeswanth");

            //    Console.WriteLine(Det.age);
            //    Console.WriteLine(Det.name);


            //Tuples t = new Tuples();
            //Console.WriteLine(t.Per());

            //Console.WriteLine(t.Calc(3, 4));

            //var pos = new List<(int id, string n, string c)>
            //{
            //    (1,"Apple","Usa"),
            //    (2,"Samsung","South korea"),
            //    (3,"Oneplus","China")

            //};

            //foreach(var p in pos)
            //{
            //    Console.WriteLine(p);
            //}
            //try {

            //    int age = int.Parse(Console.ReadLine());
            //    if(age<=20)
            //    {
            //        throw new Myexp("Age must be above 20 to have drink");
            //    }
            //    Console.WriteLine("Welcome to the club");

            //}
            //catch(Myexp e) { Console.WriteLine("Custom Exception: "+e.Message); }



            //try
            //{
            //    int x = 10; 
            //    int y = 0;
            //    int z = x / y;
            //}
            //catch(DivideByZeroException ex) when (ex.Message.Contains("zero"))
            //{
            //    Console.WriteLine("Divide by zero Exception: Cannot divide");
            //}

            //Publisher p = new Publisher();
            //Subs s=new Subs();
            //p.eve += s.Meth;

            //p.Mymeth("Yeswanth");

            //string w = "Apple,Mango,Pineapple";
            // string[] s = w[..2].Split(',');
            // char val=w[^1];
            //Money m = new Money();
            //Display d=new Display();
            //m.done += d.Show;
            //m.Withdraw(20000);\

            var arr = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            var narr = arr.Where(n => n % 2 == 0);
            foreach(var v in narr)
            {
                Console.WriteLine(v);
            }







        }
    }
}

