using Microsoft.VisualBasic;
using System;

namespace klasser_uppgift_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Class1 person1 = new Class1();
            person1.number = "0704856135";
            person1.saldo = 500;
            person1.surfkvar = 20000;
            person1.metod2(100);
            person1.metod(5000);
            person1.metod3();


        }
    }
}

