using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int e = 0;
        INICIO:
            Console.WriteLine("Digite o login: ");
            string login = Console.ReadLine().ToLower().Trim();
            if (login == "igor")
            {
                Console.WriteLine("Login Valido");
            }
            else
            {
                Console.WriteLine("Login Invalido.");
                Console.WriteLine("Digite Novamente.");
                e = e + 1;
                Console.WriteLine("Quantidade de erros: " + e);
                goto INICIO;
            }

            Console.ReadKey();

        }
    }
}
