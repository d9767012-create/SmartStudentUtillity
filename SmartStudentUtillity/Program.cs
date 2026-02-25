using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Smart Student Utility System =====");
            Console.WriteLine("1. Student Helper");
            Console.WriteLine("2. Salary Calculator");
            Console.WriteLine("3. Password Tools");
            Console.WriteLine("4. EXIT");
            Console.Write("Tanlov: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    StudentHelper();
                    break;

                case 2:
                    SalaryCalculator();
                    break;

                case 3:
                    PasswordTools();
                    break;

                case 4:
                    Console.WriteLine("\nDastur tugadi...");
                    Console.ReadKey();
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("Noto'g'ri tanlov!");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void StudentHelper()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Student Helper ===");
            Console.WriteLine("1. O'rtacha baho");
            Console.WriteLine("2. Eng yuqori baho");
            Console.WriteLine("3. Bahoni harfga ajratish");
            Console.WriteLine("4. Exit (Dasturdan chiqish)");
            Console.Write("Tanlov: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    int sum = 0;
                    for (int i = 0; i < 5; i++)
                    {
                        Console.Write($"Baho {i + 1}: ");
                        sum += Convert.ToInt32(Console.ReadLine());
                    }
                    Console.WriteLine("O'rtacha: " + (double)sum / 5);
                    Console.ReadKey();
                    break;

                case 2:
                    int max = int.MinValue;
                    for (int i = 0; i < 5; i++)
                    {
                        Console.Write($"Baho {i + 1}: ");
                        int num = Convert.ToInt32(Console.ReadLine());
                        if (num > max) max = num;
                    }
                    Console.WriteLine("Eng yuqori: " + max);
                    Console.ReadKey();
                    break;

                case 3:
                    Console.Write("Baho kiriting: ");
                    int grade = Convert.ToInt32(Console.ReadLine());

                    if (grade >= 90) Console.WriteLine("A");
                    else if (grade >= 80) Console.WriteLine("B");
                    else if (grade >= 70) Console.WriteLine("C");
                    else if (grade >= 60) Console.WriteLine("D");
                    else Console.WriteLine("F");

                    Console.ReadKey();
                    break;

                case 4:
                    Environment.Exit(0);
                    break;
            }
        }
    }

    static void SalaryCalculator()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Salary Calculator ===");
            Console.WriteLine("1. Oylik maosh");
            Console.WriteLine("2. Soliq");
            Console.WriteLine("3. Yillik daromad");
            Console.WriteLine("4. Exit (Dasturdan chiqish)");
            Console.Write("Tanlov: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Rate: ");
                    double rate = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Hours: ");
                    double hours = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Maosh: " + (rate * hours));
                    Console.ReadKey();
                    break;

                case 2:
                    Console.Write("Maosh: ");
                    double salary = Convert.ToDouble(Console.ReadLine());
                    double tax = salary > 5000000 ? salary * 0.12 : salary * 0.08;
                    Console.WriteLine("Soliq: " + tax);
                    Console.ReadKey();
                    break;

                case 3:
                    Console.Write("Oylik: ");
                    double monthly = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Yillik: " + (monthly * 12));
                    Console.ReadKey();
                    break;

                case 4:
                    Environment.Exit(0);
                    break;
            }
        }
    }

    static void PasswordTools()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Password Tools ===");
            Console.WriteLine("1. Uzunligi");
            Console.WriteLine("2. Kuchliligi");
            Console.WriteLine("3. Maskalash");
            Console.WriteLine("4. Exit (Dasturdan chiqish)");
            Console.Write("Tanlov: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Parol: ");
                    string p1 = Console.ReadLine();
                    Console.WriteLine("Uzunligi: " + p1.Length);
                    Console.ReadKey();
                    break;

                case 2:
                    Console.Write("Parol: ");
                    string p2 = Console.ReadLine();
                    bool hasUpper = false, hasDigit = false;

                    foreach (char c in p2)
                    {
                        if (char.IsUpper(c)) hasUpper = true;
                        if (char.IsDigit(c)) hasDigit = true;
                    }

                    if (p2.Length >= 8 && hasUpper && hasDigit)
                        Console.WriteLine("Strong");
                    else
                        Console.WriteLine("Weak");

                    Console.ReadKey();
                    break;

                case 3:
                    Console.Write("Parol: ");
                    string p3 = Console.ReadLine();
                    Console.WriteLine(new string('*', p3.Length));
                    Console.ReadKey();
                    break;

                case 4:
                    Environment.Exit(0);
                    break;
            }
        }
    }
}
