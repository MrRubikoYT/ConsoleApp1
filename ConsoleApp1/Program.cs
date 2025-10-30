using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] t = {
                            {-8, -14, -19, -18},
                            {25, 28, 26, 20},
                            {11, 18, 20, 25}
                       };

            Console.WriteLine("Первое задание:");
            Console.WriteLine(t[1, 3]);
            Console.WriteLine(t[2, 0]);
            Console.WriteLine();
            Console.ReadKey();



            Console.WriteLine("Второе задание:");
            for (int i = 0; i < 4; i++)
            {
                Console.Write(t[1, i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.ReadKey();



            Console.WriteLine("Третье задание:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write(t[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.ReadKey();




            Console.WriteLine("Четвертое задание:");
            Console.WriteLine("Среднее значение температуры 3 дня");
            
            int sum = 0;
            for (int i = 0;i < 4; i++)
            {
                sum += t[2, i];
            }
            sum /= 3;
            
            Console.WriteLine(sum);
            Console.WriteLine();
            Console.ReadKey();





            Console.WriteLine("Пятое задание:");
            Console.WriteLine("дни и номера метеостанций, где температура была в диапазоне 24—26 градусов.");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if ((t[i, j] >= 24) && (t[i, j] <= 26))
                    {
                        Console.WriteLine((i+1) + " метеостанция " + "," + (j+1) + " день");
                    }
                }
            }
            Console.WriteLine();
            Console.ReadKey();
        }
    }
}
