using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tema6_Ej15
{
    internal class Program
    {
        static int LeerEntero(string message)
        {
            int num;
            bool correcto;

            do
            {
                Console.Write(message);
                correcto = int.TryParse(Console.ReadLine(), out num);

                if (!correcto)
                    Console.WriteLine("Introduzca un número válido.");

            } while (!correcto);

            return num;
        }

        static List<int> LeerLista(int elementos)
        {
            List<int> listaNum = new List<int>();
            int i = 1;

            do
            {
                int num = LeerEntero($"Introduce el valor {i}/{elementos} ");

                if (num >= 0 && num <= 9)
                {
                    listaNum.Add(num);
                }                   

                else
                {
                    Console.WriteLine("Introduzca números entre 0 y 9");
                }                   

                i++;

            } while (i < elementos);

            return listaNum;
        }

        static string MostrarRepeticion (List<int>listaNum)
        {
            string texto;
            int contador = 0;
            string aste = "";
            int num = 0;            

            texto = "\n\nRESULTADO \n -------- \n";

            while(num <= 9)
            {
                for (int i = 0; i < listaNum.Count; i++)
                {
                    if (listaNum[i] == num)
                    {
                        aste += "*";
                        contador++;
                    }
                }

                texto += $"{num}: {aste} ({contador}) \n";

                num++;
                aste = "";
                contador = 0;                
            }

            return texto;         
        }



        static void Main(string[] args)
        {
            List<int> listaNum;
            int elementos;

            Console.WriteLine("Introduzca cuantos elementos quiere que tenga la lista: ");
            elementos = int.Parse(Console.ReadLine());

            listaNum = LeerLista(elementos);

            Console.WriteLine(MostrarRepeticion(listaNum));

        }
    }
}
