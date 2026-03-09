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

namespace WpfApp1
{
    /// <summary>
    /// Interação lógica para MainWindow.xam
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            ///Imprimir a mensagem:  
          Console.WriteLine (" atividade");
          Console.WriteLine (" É PRECISDO FAZER TODOS OD EXERCICIOS");
          Console.ReadLine();

          ///Imprimir seu nome:
          Console.WriteLine("atividade 2");
          Console.WriteLine("Guilherme");
          Console.ReadLine();

            ///Criar um algoritmo que imprima:
           Console.WriteLine("Atividade 3");
           Console.WriteLine("o produto entre 28 e 43 é {0}",28*43);
           Console.ReadLine();

            ///Criar um algoritmo que imprima 
           Console.WriteLine("Atividade 4");
           Console.WriteLine("a média aritmética entre os números 8, 9 e 7 é {0}", (7+8+9)/3);
           Console.ReadLine();

           ///Ler dois números inteiros e imprimir o produto.
            int i_num1 = 0;
            int i_num2 = 0;
            Console.WriteLine("Atividade 5");
            
            Console.WriteLine("Entre com o Primario Numero: ");
            i_num1 = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Entre com o segundo Numero: ");
            i_num2 = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("\nResultado entre o produto de {1} e {2} é {0}", i_num1 * i_num2, i_num1,i_num2);
            Console.ReadLine ();

            ///Obter o valor da soma de 3 números: 
            Console.WriteLine("a soma de 3 números é {0}", 7 + 8 + 9);
            Console.ReadLine();

            ///Obter a multiplicação de dois números
            Console.WriteLine("a multiplicação de dois números é {0}:", 2 * 3, 4 * 5);
            Console.ReadLine();
        } 
        
        

        
    }
}
