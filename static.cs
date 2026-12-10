using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericMethods
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Show3<string>("majid");
            Console.WriteLine("--------");
            Show2<int, string>(18, ": Ali");
            Show2<double, string>(18.50, ": mostafa");
            Console.WriteLine("--------");
            Show1<int>(20);
            Console.ReadLine();
        }

        static void Show3<T>(T value)where T : class
        {
            Console.WriteLine(value);
        }
        static void Show2<T1,T2>(T1 first,T2 secound)
        {
            Console.Write(first);
            Console.WriteLine(secound);
        }
        static void Show1<T>(T value)
        {
            Console.WriteLine(value);
        }
    }

}
