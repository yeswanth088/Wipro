using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int n = int.Parse(Console.ReadLine());
            //int[] a = new int[n];
            ////int target = int.Parse(Console.ReadLine());
            //bool found = false;

            //int max = a[0];

            //int s = 0;

            //double avg;

            //for (int i = 0; i < n; i++)
            //{

            //    a[i] = int.Parse(Console.ReadLine());
            //    //s = s + a[i]; 
            //    //if (a[i] > max)
            //    //{
            //    //    max = a[i];
            //    //}
            //}
            //int min = a[0];
            //for (int i = 1; i < n; i++)
            //{
            //    if(a[i] < min)
            //    {
            //        min = a[i];
            //    }
            //}
            //Console.WriteLine(min);
            //avg =(double) s / n;
            //Console.WriteLine(avg);

            //int c = 0;
            //int co = 0;
            //for(int i = 0; i < n; i+=2)
            //{
            //    c++;

            //}
            //for(int i = 1; i < n; i += 2)
            //{
            //    co++;
            //}
            //Console.WriteLine("Even Count: " +c);
            //Console.WriteLine("Odd Count: " + co);

            //for (int i = 0; i < n; i++)
            //{
            //    a[i] = int.Parse(Console.ReadLine());
            //}
            //for (int i = 0; i < n; i++)
            //{
            //    if (a[i] == target)
            //    {
            //        Console.WriteLine("Element found " + i);
            //        found = true;
            //    }

            //}
            //if (!found)
            //{
            //    Console.WriteLine("No found");
            //}
            //int[] b= new int[a.Length];
            //Array.Copy(a, b, a.Length);
            //foreach(int i in b)
            //Console.WriteLine("Array b is: "+i);
            //}

            //for (int i = 0; i < n; i++)
            //{
            //    a[i] = int.Parse(Console.ReadLine());

            //}

            //int[] rev = new int[a.Length];
            //int j = 0;
            //for (int i = a.Length-1; i>=0; i--)
            //{
            //    rev[j] = a[i];
            //    j++;



            //}
            //foreach(int i in rev)
            //{
            //    Console.WriteLine(i);
            //}
            //for(int i=0;i<n;i+=2)
            //{

            //        Console.WriteLine(i);

            //}

            //for(int i = 0; i < n; i++)
            //{
            //    a[i]=int.Parse(Console.ReadLine()); 

            //}
            //for(int i = 0; i < n-1; i++)
            //{
            //    for(int j=0;j<n-i-1;j++)
            //    {
            //        if (a[j]< a[j+1])
            //        {
            //            int temp = a[j+1];
            //            a[j+1] = a[j];
            //            a[j] = temp;
            //        }
            //    }
            //}
            //foreach (int i in a)
            //{
            //    Console.WriteLine(i);
            //}

            int n=int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());

                Selection s = new Selection();
                s.Sort(arr);

                foreach (int y in arr)
                {
                    Console.WriteLine("\n\n" + y);
                }
                int tar = 50;
                int p = Array.BinarySearch(arr, tar);
                Console.WriteLine($"{arr[p]} is in the index {p}");




            }
            
        }
    }
}