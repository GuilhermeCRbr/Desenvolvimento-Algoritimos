using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiliar_FuncGeral
{
    internal class Program
    {
        /**********************************************************
        Nome da Função: PegaRange
             Parametro: string
               Retorno: int
           Dt. Criação: 27/10/2025
         Dt. Alteração: --/--/----
            Observação: Esta função é responsável por receber e 
                        validar uma entrada numérica inteira 
                        dentro de um limite numérico.
            Criada por: mFacine (Monstro)
        ***********************************************************/
        public int PegaRange(string s_Msg, int i_Ini, int i_Fim)
        {
            int i_Result = 0;
            bool b_Valida = false;
            do
            {
                Console.Write(s_Msg);
                b_Valida = int.TryParse(Console.ReadLine(), out i_Result)
                    && i_Result >= i_Ini && i_Result <= i_Fim;
            } while (!b_Valida);
            return i_Result;
        }

        /**********************************************************
        Nome da Função: PegaInt
             Parametro: string
               Retorno: int
           Dt. Criação: 27/10/2025
         Dt. Alteração: --/--/----
            Observação: Esta função é responsável por receber e 
                        validar uma entrada numérica inteira.
            Criada por: mFacine (Monstro)
        ***********************************************************/
        public int PegaInt(string s_Msg)
        {
            int i_Result = 0;
            bool b_Valida = false;
            do
            {
                Console.Write(s_Msg);
                b_Valida = int.TryParse(Console.ReadLine(), out i_Result);
            } while (!b_Valida);
            return i_Result;
        }

        /**********************************************************
        Nome da Função: PegaDouble
             Parametro: string
               Retorno: double
           Dt. Criação: 27/10/2025
         Dt. Alteração: --/--/----
            Observação: Esta função é responsável por receber e 
                        validar uma entrada numérica double.
            Criada por: mFacine (Monstro)
        ***********************************************************/
        public double Pegadouble(string s_Msg)
        {
            double d_Result = 0;
            bool b_Valida = false;
            do
            {
                Console.Write(s_Msg);
                b_Valida = double.TryParse(Console.ReadLine(), out d_Result);
            } while (!b_Valida);
            return d_Result;
        }

        /**********************************************************
        Nome da Função: PegaDateTime
             Parametro: string
               Retorno: DateTime
           Dt. Criação: 27/10/2025
         Dt. Alteração: --/--/----
            Observação: Esta função é responsável por receber e 
                        validar uma entrada DateTime.
            Criada por: mFacine (Monstro)
        ***********************************************************/
        public DateTime PegaDateTime(string s_Msg)
        {
            DateTime dt_Result = DateTime.MinValue;
            bool b_Valida = false;
            do
            {
                Console.Write(s_Msg);
                b_Valida = DateTime.TryParse(Console.ReadLine(), out dt_Result);
            } while (!b_Valida);
            return dt_Result;
        }

        /**********************************************************
        Nome da Função: PegaString
             Parametro: string
               Retorno: string
           Dt. Criação: 27/10/2025
         Dt. Alteração: --/--/----
            Observação: Esta função é responsável por receber a 
                        entrada string.
            Criada por: mFacine (Monstro)
        ***********************************************************/
        public string Pegastring(string s_Msg)
        {
            Console.Write(s_Msg);
            return Console.ReadLine();
        }
    }
}

    

