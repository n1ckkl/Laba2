class Program
{
    static void Main()
    {
        // Дана строка из заглавных латинских букв и точек. Определите максимальное
        // количество идущих подряд символов, среди которых нет букв Y, а количество точек не
        // превышает 5
        string allowedChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ.";
        System.Console.WriteLine("Для выхода из программы введите ПРОБЕЛ");
        
        while (true)
        {
            System.Console.WriteLine("Введите строку");
            string? userData = System.Console.ReadLine();
            
            switch (userData)
            {
                case " ":
                    {
                        System.Console.WriteLine("Программа завершена");
                        return;
                    }
                case "":
                    {
                        System.Console.WriteLine("Вы ничего не ввели :(");
                        break;
                    }
                default:
                    {
                        bool isValid = true;
                        foreach (char elem in userData)
                        {
                            if (!allowedChars.Contains(elem))
                            {
                                System.Console.WriteLine($"Разрешены только заглавные буквы и точки");
                                isValid = false;
                                break;
                            }
                        }
                        if (!isValid) 
                            continue;
                        int maxLength = 0;
                        int currentLength = 0;
                        int dotCount = 0;
                        for (int i = 0; i < userData.Length; i++)
                        {
                            char currentChar = userData[i];
                            
                            if (currentChar == 'Y')
                            {
                                currentLength = 0;
                                dotCount = 0;
                            }
                            else
                            {
                                currentLength++;
                                if (currentChar == '.')
                                {
                                    dotCount++;
                                }
                                
                                if (dotCount > 5)
                                {
                                    for (int j = i - currentLength + 1; j <= i; j++)
                                    {
                                        if (userData[j] == '.')
                                        {
                                            currentLength = i - j;
                                            dotCount--;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (currentLength > maxLength)
                            {
                                maxLength = currentLength;
                            }
                        }
                        System.Console.WriteLine($"Максимальная длина подстроки: {maxLength}");
                        break;
                    }
            }
        }
    }
}