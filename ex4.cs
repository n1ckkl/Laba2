using System;
using System.Collections.Generic;
using System.Linq;

namespace Csharp
{
    class Program
    {
        static void Main()
        {

            /// Из заданного текста выбрать и напечатать те символы, которые встречаются в нем
            /// ровно один раз (в том порядке, как они встречаются в тексте).
            
            System.Console.WriteLine("Для выхода из программы введите ПРОБЕЛ");
            while (true)
            {
                System.Console.WriteLine("\nВведите текст:");
                string? data = Console.ReadLine();
                if(data == " ") 
                {
                    System.Console.WriteLine("Программа завершена.");
                    break;
                }
                else if(data == null) System.Console.WriteLine("Введите текст");
                else
                {
                    List<char> elements = new List<char>();
                    foreach(char elem in data)
                    {
                        if(data.Count(elem) == 1) elements.Add(elem);
                    }
                    if(elements.Count >= 1) System.Console.WriteLine($"Символы, встречающиеся ровно один раз: {string.Join(" ,", elements)}.");
                    else System.Console.WriteLine("Символов, встречающихся в тексте ровно один раз, нет.");
                }
            }

        }
    }
}

