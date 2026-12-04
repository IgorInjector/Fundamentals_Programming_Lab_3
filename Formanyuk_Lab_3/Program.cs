using System.Diagnostics;

namespace Formanyuk_Lab_3
{
    internal class Program
    {
        const double PI = Math.PI;
        static void Main(string[] args)
        {
            bool exit = false;
            int vibor;

            while (!exit)
            {
                Console.WriteLine("\nВыберете действие: ");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход\n");
                vibor = ReadIntNumber("Выбор: ");

                switch (vibor)
                {
                    case 1:
                        GuessAnswer();
                        break;
                    case 2:
                        AboutAuthor();
                        break;
                    case 3:
                        SortSpisok();
                        break;
                    case 4:
                        exit = Exit();
                        break;
                    default:
                        Console.WriteLine("Некорректный ввод\n");
                        break;
                }
            }
            Console.ReadKey();
        }
        static int[] copySpisok(int[] spisok)
        {
            int[] copy = new int[spisok.Length];
            for (int i = 0; i < spisok.Length; i++)
            {
                copy[i] = spisok[i];
            }
            return copy;
        }
        static void PrintSpisok(int[] spisok)
        {
            if (spisok.Length > 10)
            {
                Console.WriteLine("Массив не может быть выведен на экран, так как длина массива больше 10");
                return;
            }
            for (int i = 0; i < spisok.Length; i++)
            {
                Console.Write(spisok[i] + " ");
            }
            Console.WriteLine();
        }

        static int[] RandomZapolnenie(int[] spisok)
        {
            Random rnd = new Random();
            for (int i = 0; i < spisok.Length; i++)
            {
                spisok[i] = rnd.Next(-100, 100);
            }
            return spisok;
        }

        static int InputLenght()
        {
            int lenght;
            lenght = ReadIntNumber("Введите длину массива:");
            while (lenght <= 0)
            {
                lenght = ReadIntNumber("Введите длину массива >0:");
            }
            return lenght;
        }

        static int[] CreateMassiv(int lenght)
        {
            int[] spisok = new int[lenght];
            spisok = RandomZapolnenie(spisok);
            return spisok;
        }
        static void SortSpisok()
        {
            int lenght = InputLenght();
            int[] originalSpisok = CreateMassiv(lenght);
            int[] copy1 = copySpisok(originalSpisok);
            int[] copy2 = copySpisok(originalSpisok);
            Console.WriteLine("Массив до сортировки: ");
            PrintSpisok(originalSpisok);

            var timer1 = Stopwatch.StartNew();
            ShellSort(copy1);
            timer1.Stop();

            var timer2 = Stopwatch.StartNew();
            BubbleSort(copy2);
            timer2.Stop();

            Console.WriteLine($"Сортировка Шелла за {timer1.ElapsedTicks} тиков");
            PrintSpisok(copy1);

            Console.WriteLine($"Сортировка пузырьком за {timer2.ElapsedTicks} тиков");
            PrintSpisok(copy2);

            if (timer1.ElapsedTicks > timer2.ElapsedTicks)
            {
                Console.WriteLine($"\n Сортировка Пузырьком выполнилась быстрее на {Math.Abs(timer1.ElapsedTicks - timer2.ElapsedTicks)} тиков");
            }
            else if (timer1.ElapsedTicks < timer2.ElapsedTicks)
            {
                Console.WriteLine($"\n Сортировка Шелла выполнилась быстрее на {Math.Abs(timer1.ElapsedTicks - timer2.ElapsedTicks)} тиков");
            }
            else
            {
                Console.WriteLine("\nВремя сортировки одинаково для обоих вариантов");
            }

        }

        static int[] BubbleSort(int[] spisok)
        {
            for (int i = 0; i < spisok.Length - 1; i++)
            {
                for (int j = 0; j < spisok.Length - 1 - i; j++)
                {
                    if (spisok[j] > spisok[j + 1])
                    {
                        int chislo = spisok[j];
                        spisok[j] = spisok[j + 1];
                        spisok[j + 1] = chislo;
                    }
                }
            }
            return spisok;
        }
        static int[] ShellSort(int[] spisok)
        {
            for (int i = spisok.Length / 2; i > 0; i = i / 2)
            {
                for (int j = i; j < spisok.Length; j++)
                {
                    int chislo = spisok[j];
                    int k = j;

                    while (k >= i && spisok[k - i] > chislo)
                    {
                        spisok[k] = spisok[k - i];
                        k = k - i;
                    }
                    spisok[k] = chislo;
                }
            }
            return spisok;
        }

        static int ReadIntNumber(string stroka)
        {
            Console.Write(stroka);
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Выбор: ");
            }
            return value;
        }

        static double ReadDoubleNumber(string stroka)
        {
            Console.Write(stroka);
            double value;
            while (!double.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Выбор: ");
            }
            return value;
        }

        static double CalculationFunction(double a, double b)
        {
            double a1r = a * PI / 180;
            double c = Math.Pow(Math.Cos(PI), 7);
            double l = Math.Sqrt(Math.Log(Math.Pow(b, 4)));
            double s = Math.Sin(Math.Pow((PI / 2) + a1r, 2));
            if (s == 0)
            {
                Console.WriteLine("Знаменатель равен 0. НЕЛЬЗЯ делить на 0\n");
                return double.NaN;
            }
            double res = (c + l) / s;
            res = Math.Round(res, 2);
            return res;
        }
        static bool Exit()
        {
            Console.Write("Вы уверены что хотите выйти? Д/Н ");
            string exitAns = Console.ReadLine();
            while (exitAns != "Д" && exitAns != "Н")
            {
                Console.WriteLine("Неверный ввод");
                Console.Write("Вы уверены что хотите выйти? Д/Н ");
                exitAns = Console.ReadLine();
            }
            if (exitAns == "Д")
            {
                Console.WriteLine("Выход...");
                return true;
            }
            else if (exitAns == "Н")
            {
                return false;
            }
            return false;
        }


        static void GuessGame(double res)
        {
            int countToTry = 3;
            double userAsw;
            if (double.IsNaN(res))
            {
                return;
            }
            while (countToTry > 0)
            {
                userAsw = ReadDoubleNumber("Введите предполагаемый ответ: ");
                if (Math.Round(userAsw, 2) == res)
                {
                    Console.WriteLine("Верный ответ!\n");
                    return;
                }
                else
                {
                    Console.WriteLine($"Неверный ответ. У вас осталось {countToTry - 1} попыток!");
                    countToTry -= 1;
                }
            }
            Console.WriteLine($"У вас закончились попытки! Верный ответ: {res}\n");
        }
        static void GuessAnswer()
        {
            double a, b;

            a = ReadDoubleNumber("Введите значение а: ");
            b = ReadDoubleNumber("Введите значение b: ");
            while (b == 0 || Math.Abs(b) < 1)
            {
                b = ReadDoubleNumber("Введите значение b: ");
            }

            double res = CalculationFunction(a, b);
            GuessGame(res);

        }

        static void AboutAuthor()
        {
            Console.WriteLine("ФИО: Форманюк Игорь Алексеевич\nГруппа: 6103-090301D\n");
        }


    }
}
