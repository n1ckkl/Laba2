using System;
using System.Collections.Generic;
using System.Linq;

namespace Csharp
{
    class Program
    {
        static void Main()
        {
            System.Console.WriteLine("Для выхода из программы введите ПРОБЕЛ");
            while (true)
            {
                System.Console.WriteLine("Введите текст:");
                string? data = System.Console.ReadLine();
                if(data == " ")
                {
                    System.Console.WriteLine("Программа завершена");
                    break;
                }
                else if(data == null) System.Console.WriteLine("Вы ничего не ввели :(");
                else
                {
                    int energy = 0;
                    string accepted_symbols_1 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
                    string accepted_symbols_2 = "=+-'\"";
                    string accepted_symbols_3 = "()"; 
                    string accepted_symbols_4 = "{}<>[]"; 
                    string accepted_symbols_5 = "0123456789";
                    var chars = new Dictionary<string, int>()
                    {
                        { "a", 1 }, { "b", 2 }, { "c", 3 }, { "d", 4 }, { "e", 5 }, { "f", 6 }, { "g", 7 }, { "h", 8 }, { "i", 9 }, { "j", 1 }, { "k", 2 },
                        { "l", 3 }, { "m", 4 }, { "n", 5 }, { "o", 6 }, { "p", 7 }, { "q", 8 }, { "r", 9 }, { "s", 10 }, { "t", 2 }, { "u", 3 }, { "v", 4 },
                        { "w", 5 }, { "x", 6 }, { "y", 7 }, { "z", 8 },

                        { "A", 11 }, { "B", 12 }, { "C", 13 }, { "D", 14 }, { "E", 15 }, { "F", 16 }, { "G", 17 }, { "H", 18 }, { "I", 19 }, { "J", 11 }, { "K", 12 },
                        { "L", 13 }, { "M", 14 }, { "N", 15 }, { "O", 16 }, { "P", 17 }, { "Q", 18 }, { "R", 19 }, { "S", 20 }, { "T", 12 }, { "U", 13 }, { "V", 14 },
                        { "W", 15 }, { "X", 16 }, { "Y", 17 }, { "Z", 18 }
                    };
                    foreach(char elem in data)
                    {
                        if(elem == ' ') energy += 4;
                        if(elem == '.') energy += 5;
                        if(elem == ';') energy += 7;
                        if(elem == ',') energy += 2;
                        if(accepted_symbols_1.Contains(elem)) energy += chars[char.ToString(elem)];
                        if(accepted_symbols_2.Contains(elem)) energy += 3;
                        if(accepted_symbols_3.Contains(elem)) energy += 1;
                        if(accepted_symbols_4.Contains(elem)) energy += 8;
                        if(accepted_symbols_5.Contains(elem)) energy += (13 - (elem - '0'));
                    }
                    System.Console.WriteLine($"Количество затраченой энергии: {energy}");
                }
            }
        }
    }
}

