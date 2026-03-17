using System.Reflection.PortableExecutable;

class Program
{
    static void Main()
    {
        // Подсчитать, из скольких разных слов состоит данное предложение.
        string specialChars = ".,-!?:;";
        System.Console.WriteLine("Для выхода из программы введите ПРОБЕЛ");
        while (true)
        {
            System.Console.WriteLine("Введите предложение:");
            string? userData = Console.ReadLine();
            switch (userData)
            {
                case " ":
                {
                    System.Console.WriteLine("Программа завершена");
                    return;
                }
                case "":
                {
                    System.Console.WriteLine("Вы ничего не вввели :(");
                    break;
                }
                default:
                {
                    string modifiedData = userData.ToLower();
                    string modifiedDataCopy = modifiedData;
                    foreach(char elem in modifiedDataCopy)
                        {
                            if(specialChars.Contains(elem)) modifiedData = modifiedData.Replace(elem.ToString(), "");
                        }
                    List<string> wordsFromData = modifiedData.Split(' ').ToList();
                    System.Console.WriteLine($"Предложение состоит из {wordsFromData.Distinct().Count()} разных слов");
                    break;     
                }
            }
        }
    }
}