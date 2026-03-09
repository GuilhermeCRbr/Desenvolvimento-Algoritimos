using System;

us

namespace _12._09._24
{
    /// <summary>
    /// Interação lógica para MainWindow.xam
    /// </summary>
    p
        {
            {
              static void Main(string[] args)
                {
                ///nome do domínio de um endereço de e-mail

                string s_EMail = "", s_Domain = "";
                int i_Dex = 0;
            
                s_EMail = "joao.silva@gmail.com";
                i_Dex = s_EMail.IndexOf("@");
                s_Domain = s_EMail.Substring(i_Dex + 1);

                Console.WriteLine(s_Domain);
                Console.ReadLine();

              ///Obter os quatro últimos dígitos de um número de cartão de crédito
                string s_CardNum = "", s_UltimosQuatro = "";

                s_CardNum = "1234 5678 9012 3456";
                s_UltimosQuatro = s_CardNum.Substring(s_CardNum.Length - 4);

                Console.WriteLine(s_UltimosQuatro);
                Console.ReadLine();


                ///Dividir nome e sobrenome   
                string s_Nm = "", s_PriNm = "", s_UltNm = "";
                int i_Dex = 0;

                s_Nm = "João Silva";
                i_Dex = s_Nm.IndexOf(" ");
                s_PriNm = s_Nm.Substring(0, i_Dex);
                s_UltNm = s_Nm.Substring(i_Dex + 1);

                Console.WriteLine(s_PriNm);
                Console.WriteLine(s_UltNm);
                Console.ReadLine();



                ///Obter uma data no formato YYYY-MM-DD  
                string s_datahora = "", s_data = "", s_hora = "";

                 s_datahora = "2023-10-11 14:23:45";
                 s_data = s_datahora.Substring(0, 10);
                 s_hora = s_datahora.Substring(11, 8);

                Console.WriteLine(s_data);
                Console.WriteLine(s_hora);
                Console.ReadLine();


                ///Extrair um código de área de um número de telefone  
                string s_Cel = "", s_Area = "";
                s_Cel = "(016) 98765-4321";
                s_Area = s_Cel.Substring(1, 3);

                Console.WriteLine(s_Area);
                Console.ReadLine();


                ///Crie um programa que receba duas frases com mais de 30 caracteres.

                string s_Palavra1 = "", s_Palavra2 = "", s_Variavel1 = "", s_Variavel2 = "";
                Console.Write("Digite A 1ª palavra: ");
                s_Palavra1 = Console.ReadLine();
                Console.Write("Digite 2ª palavra: ");
                s_Palavra2 = Console.ReadLine();
                Console.Write("\n concatenação da 1ª com a 2ª palavra é {0}", s_Variavel2);
                Console.Write("\n primeiro caractere da 1ª palavra  é {0}", s_Palavra1.Substring(0, 1));
                Console.Write("\n primeiro caractere da 2ª palavra  é {0}", s_Palavra2.Substring(0, 1));
                Console.Write("\n último caractere da 2ª palavra é {0}", s_Palavra2.Substring(s_Palavra2.Length - 1, 1));
                Console.Write("\n último caractere da 1ª palavra é {0}", s_Palavra1.Substring(s_Palavra2.Length - 1, 1));
                Console.Write("\n todos os caracteres menos o primeiro da 2ª variável são {0}", s_Variavel2.Substring(1));
                Console.Write("\n todos os caracteres menos o primeiro da 1ª variável são {0}", s_Variavel1.Substring(1));
                Console.ReadLine();

            
            
        }

    }
}
