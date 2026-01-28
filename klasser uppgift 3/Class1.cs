using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace klasser_uppgift_3
{


    internal class Class1
    {
        public string number;
        public int saldo;
        public int surfkvar;



        public void metod(int saldo)
        {
            if (saldo > surfkvar)
            {
                Console.WriteLine("Du har inte tillräckligt med surf kvar.");
            }
            else
            {
                surfkvar -= saldo;
                Console.WriteLine("du har nu " + saldo + " MB surfkvar");
            }
        }

        public void metod2(int minuter)
        {
            if (minuter > saldo)
            {
                Console.WriteLine("Du har inte tillräckligt med minuter kvar.");
            }
            else
            {
                saldo -= minuter;
                Console.WriteLine("du har nu " + saldo + " minuter kvar");
            }
        }

                public void metod3 ()
        {
            int number = 0704856135;

            Console.WriteLine("Ditt saldo är " + saldo + " och du har " + surfkvar + " MB surf kvar.");
        }

        }
    }

