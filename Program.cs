using System.Diagnostics;
using System.Reflection;

namespace DZ_Process_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Завдання 1
            //Розробіть додаток, який уміє запускати дочірній процес і очікувати його завершення. Коли дочірній процес завершено, батьківський додаток має відобразити код завершення.

            Process process = new Process();
            string path = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + @"..\..\..\..\CreateProc\" + "ConsoleAppConnectProcess.exe";

            process.StartInfo.CreateNoWindow = false;
            process.StartInfo.FileName = path;
            //process.StartInfo.Arguments = "GetDirectoryName(Assembly.GetEntryAssembly";

            //process.Start();
            //Console.Read();
            //process.WaitForExit();
            //Console.WriteLine(process.ExitCode);

            //Завдання 2
            //Розробіть додаток, який вміє запускати дочірній процес. Залежно від вибору користувача батьківський застосунок має очікувати завершення дочірнього процесу та відображати код завершення або примусово завершувати роботу дочірнього процесу.

            Console.WriteLine("1 батьківський застосунок має очікувати завершення дочірнього процесу та відображати код завершення\n\n2 примусово завершувати роботу дочірнього процесу\n");
            string choise = Console.ReadLine().Trim();

            process.StartInfo.Arguments = @"1 2 3 4 5";
            process.Start();

            if (choise == "1")
            {
                process.WaitForExit();
                Console.WriteLine(process.ExitCode);
            }
            else if (choise == "2")
            {
                process.Kill();
                Console.WriteLine("Процесс был принудительно завершён");
            }
            else
            {
                Console.WriteLine("Неверный выбор");
            }


            //Завдання 3
            //Розробіть додаток, який вміє запускати дочірній процес і передавати йому аргументи командного рядка. Як аргументи мають бути два числа й операція, яку необхідно виконати. Наприклад, аргументи:
            //7
            //3
            //+
            //Дочірній процес має відобразити аргументи і вивести результат додавання 10 на екран.

            //process.StartInfo.Arguments = "7 3 +";
            //process.Start();

            //Завдання 4
            //Розробіть додаток, який вміє запускати дочірній процес і передавати йому аргументи командного рядка. Як аргументи мають бути шлях до файлу та слово для пошуку.Наприклад, аргументи:
            //        E:\someFolder
            //        bicycle
            //Дочірній процес має відобразити кількість разів, скільки слово bicycle зустрічається у файлі.

            //process.StartInfo.Arguments = @"F:\text.txt додаток";
            //process.Start();
        }
    }
}
