using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace atividade13._09._24
{
    /// <summary>
    /// Interação lógica para MainWindow.xam
    /// </summary>
    using System;
    class Program

    {
        

        {

            ///Ler um número e descubra se um número é par ou ímpar em 
            int nro = 0;
            Console.Write("Digite um número: ");
            nro = Convert.ToInt16(Console.ReadLine());
            if (nro % 2 == 0)
            {
                Console.WriteLine("Numero é par {0}");
            }
            else
            {
                Console.WriteLine("Numero é impar {0}");
            }


            ///Ler dois números e descubra se o primeiro é maior ou menor 

            

            x = Convert.ToInt16(Console.ReadLine());
            if (x > 0)
            {
                Console.WriteLine("o valor digitado é maior 0");
            }
            else
            {
                if (x < 0)
                {
                    Console.WriteLine("o valor digitado é menor 0");
                }
                else
                {
                    Console.WriteLine("o valor digitado é igual 0");
                }
            }


            /// Ler duas palavras e verifique qual delas tem o maior número de caracteres e mostre o resultado da seguinte forma
            string s_Palavra1 = "", s_Palavra2 = "";
            int z = 0, y = 0;

            Console.WriteLine("Digite a 1ª palavra: ");
            s_Palavra1 = Console.ReadLine();

            Console.Write("Digite a 2ª palavra: ");
            s_Palavra2 = Console.ReadLine();

            z = s_Palavra1.Length;
            y = s_Palavra2.Length;

            if (z > y)
            {
                Console.WriteLine("A palavra {0} possui o maior número de caracteres com {1} caracteres", s_Palavra1, z);
            }
            else 
            {
                if (y > z)
                {
                 Console.WriteLine("A palavra {0} possui o maior número de caracteres com {1} caracteres", s_Palavra2, y);
                }
                else
                {
                 Console.WriteLine("As palavras {0} e {1} possuem {2} caracteres cada uma", s_Palavra1, s_Palavra2, z);
                }
            }




        }
    }   
}

