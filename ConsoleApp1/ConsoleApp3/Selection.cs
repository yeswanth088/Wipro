using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Selection
    {
        public void Sort(int[] arr)
        {
            for (int i = 0; i < arr.Length-1; i++)
            {
                int ind = i;
                for (int j = i + 1; j < arr.Length; j++)
                {

                    if (arr[j] < arr[ind])
                    {
                        ind = j;
                    }
                }
                    int temp = arr[i];
                    arr[i] = arr[ind];
                    arr[ind] = temp;

                
                

            }

        }
    }
}
