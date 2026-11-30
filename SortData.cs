using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{
    internal class SortData
    {
        public string SortByUsername()
        {
            List<LoginAttempts> sorted = new List<LoginAttempts>(LoginAttempts);
            int[] arr = { };
            for (int i = 0; i < arr.Length - 1; i++) 
            { 
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j+1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        
                    }
                }

        }
        public string ExecuteSortByUsername()
        {
    }
}
