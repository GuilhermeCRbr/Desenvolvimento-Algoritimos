using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.NetworkInformation;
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

namespace atividade_26._09._2024
{
    /// <summary>
    /// Interação lógica para MainWindow.xam
    /// </summary>
    public partial class MainWindow : Window
    {
        static void Main(string[] args)
        {
            ///Cálculo de Média


            double nota1 = 0;
            double nota2 = 0;
            double nota3 = 0;
            double media = 0;

            Console.WriteLine("Digite a 1ª Nota: ");
            nota1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a 2ª Nota: ");
            nota2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a 3ª Nota: ");
            nota3 = Convert.ToDouble(Console.ReadLine());

            {
            media = (nota1 + nota2 + nota3) / 3;

            if (media > 7)
            {
                Console.WriteLine("Aprovado");
            }
                else
                {
                    if (5 <= media && media < 7)
                    {
                        Console.WriteLine("recuperação");
                    }
                    else
                    {

                        if (media < 5)
                        {
                            Console.WriteLine("Reprovado");
                        }
                    }
                }
            Console.ReadLine();
            
            /// Classificação de Idade


            double idade = 0;
            double identificador = 0;

            Console.WriteLine("Idade: ");
            idade = Convert.ToDouble(Console.ReadLine());

            identificador = idade;


            if (identificador > 12)
            {
               Console.WriteLine("Criança");
            }
                else
                {
                    if (13 <= identificador && identificador > 17)
                    {
                        Console.WriteLine("Adolescente");
                    }
                    else
                    {

                        if (18 <= identificador && identificador > 64)
                        {
                            Console.WriteLine("Adulto");
                        }

                        else
                        {

                            if (identificador < 65)
                            {
                                Console.WriteLine("Idoso");
                            }
                        }
                    }
                }
            Console.ReadLine();

                /// Conversão de Temperatura

            double C = 0;
            double F = 0;

            Console.WriteLine("inserA uma temperatura em Celsius: ");
            C = Convert.ToDouble(Console.ReadLine());

            F = (C * (9 / 5) + 32);

            if (F > 30)
            {
               Console.WriteLine("a temperatura é quente");
            }
            else
            {
                if (15 <= F && F > 30)
                {
                    Console.WriteLine("a temperatura é amena");
                }
                else
                {

                    if (F < 15)
                    {
                       Console.WriteLine("a temperatura é fria");
                    }
                }
            }
            Console.ReadLine();

                /// Cálculo de Desconto

            double desconto = 0;
            double preço = 0;

            Console.WriteLine("Digte um numero: ");
            preço = Convert.ToDouble(Console.ReadLine());

            if (preço > 100)
            {
            Console.WriteLine("5% de desconto");
            }
                else
                {
                    if (100 <= preço && preço > 500)
                    {
                        Console.WriteLine("10% de desconto");
                    }
                    else
                    {

                        if (preço < 500)
                        {
                            Console.WriteLine("15% de desconto");
                        }
                    }
                }
            Console.ReadLine();


                ///Calculadora
            int i_Opcao = 0;
            double d_Nota1 = 0;
            double d_Nota2 = 0;
            double d_Resp = 0;

            Console.WriteLine("Menu Calculadora:");
            Console.WriteLine("1 - Adição");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Divisão");
            Console.WriteLine("4 - Multiplicação");
            Console.Write("Entre com sua opção (1, 2, 3 ou 4): ");

            i_Opcao = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("Entre com o primeiro número:");
            d_Nota1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Entre com o segundo número:");
            d_Nota2 = Convert.ToDouble(Console.ReadLine());

            if (i_Opcao == 1)
            {
                    d_Resp = d_Nota1 + d_Nota2;
            }
            else
            {
                if (i_Opcao == 2)
                {
                    d_Resp = d_Nota1 - d_Nota2;
                }
                else
                {
                    if (i_Opcao == 3)
                    {
                        if (d_Nota2 != 0)
                        {
                            d_Resp = d_Nota1 / d_Nota2;
                        }
                        else
                        {
                            Console.WriteLine("Não existe divisão por zero");
                            return;
                        }
                    }
                    else
                    {
                        if (i_Opcao == 4)
                        {
                            d_Resp = d_Nota1 * d_Nota2;
                        }
                    }
                }
            }

            Console.WriteLine("A resposta é {0}", d_Resp);
            Console.ReadLine();
                    
                    
                


            }
        }
    }

}
