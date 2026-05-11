using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_ex
{
    class MyClass
    {
     public void Greet()
        {
            Console.WriteLine("Hello, Welcome to the Methods"); 
        }
        public void Add()
        {
            int a, b, c;
            a = 10;
            b = 20;
            c = a + b;
            Console.WriteLine("The sum of a and b is:" + c);
        }
        public void Add(int a ,int b)
        {
            int c;
            c = a + b;
            Console.WriteLine("The Sum Of a and b is:" + c);
        }
        public void Greet(int x)
        {
            Console.WriteLine("Hello, Welcome to the methods!" + x);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass myclass = new MyClass();
            myclass.Greet();
            myclass.Add();
            myclass.Add(10,20);
            myclass.Greet(10);

        }
    }
}
