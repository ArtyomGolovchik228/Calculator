using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ФИНАНСОВЫЙ КАЛЬКУЛЯТОР ===");
            Console.WriteLine("1. Расчет кредита");
            Console.WriteLine("2. Конвертер валют");
            Console.WriteLine("3. Калькулятор вкладов");
            Console.WriteLine("4. Выход");
            Console.Write("Выберите опцию: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreditCalculator();
                    break;
                case "2":
                    CurrencyConverter();
                    break;
                case "3":
                    DepositCalculator();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Неверный выбор.");
                    Pause();
                    break;
            }
        }
    }

    static void CreditCalculator()
    {
        Console.Clear();
        Console.WriteLine("=== Расчет кредита ===");

        double sum = ReadDouble("Сумма кредита (руб): ");
        int months = ReadInt("Срок кредита (месяцев): ");
        double rate = ReadDouble("Процентная ставка (% годовых): ");

        double monthlyRate = rate / 100 / 12;

        double payment = sum * (monthlyRate * Math.Pow(1 + monthlyRate, months)) /
                         (Math.Pow(1 + monthlyRate, months) - 1);

        double total = payment * months;
        double overpayment = total - sum;

        Console.WriteLine($"\nЕжемесячный платеж: {payment:F2}");
        Console.WriteLine($"Общая сумма выплат: {total:F2}");
        Console.WriteLine($"Переплата: {overpayment:F2}");

        Pause();
    }

    static void CurrencyConverter()
    {
        Console.Clear();
        Console.WriteLine("=== Конвертер валют ===");

        Console.Write("Исходная валюта (RUB/USD/EUR): ");
        string from = Console.ReadLine().ToUpper();

        Console.Write("Целевая валюта (RUB/USD/EUR): ");
        string to = Console.ReadLine().ToUpper();

        double amount = ReadDouble("Сумма: ");

        double result = ConvertCurrency(from, to, amount);

        Console.WriteLine($"\nРезультат: {result:F2} {to}");
        Pause();
    }

    static double ConvertCurrency(string from, string to, double amount)
    {
        if (from == to) return amount;

        double usdToRub = 90.0;
        double eurToRub = 98.5;
        double eurToUsd = 1.09;

        if (from == "USD" && to == "RUB") return amount * usdToRub;
        if (from == "RUB" && to == "USD") return amount / usdToRub;

        if (from == "EUR" && to == "RUB") return amount * eurToRub;
        if (from == "RUB" && to == "EUR") return amount / eurToRub;

        if (from == "EUR" && to == "USD") return amount * eurToUsd;
        if (from == "USD" && to == "EUR") return amount / eurToUsd;

        Console.WriteLine("Ошибка валют.");
        return 0;
    }

    static void DepositCalculator()
    {
        Console.Clear();
        Console.WriteLine("=== Калькулятор вкладов ===");

        double sum = ReadDouble("Сумма вклада (руб): ");
        int months = ReadInt("Срок вклада (месяцев): ");
        double rate = ReadDouble("Процентная ставка (% годовых): ");

        Console.Write("Тип вклада (1 - с капитализацией, 2 - без): ");
        string type = Console.ReadLine();

        double finalAmount;
        double income;

        if (type == "1")
        {
            finalAmount = sum * Math.Pow(1 + rate / 100 / 12, months);
            income = finalAmount - sum;
        }
        else
        {
            income = sum * rate * months / 12 / 100;
            finalAmount = sum + income;
        }

        Console.WriteLine($"\nДоход: {income:F2}");
        Console.WriteLine($"Итоговая сумма: {finalAmount:F2}");

        Pause();
    }

    static double ReadDouble(string message)
    {
        double value;
        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), out value) && value > 0)
                return value;

            Console.WriteLine("Введите корректное положительное число.");
        }
    }

    static int ReadInt(string message)
    {
        int value;
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out value) && value > 0)
                return value;

            Console.WriteLine("Введите корректное целое число.");
        }
    }

    static void Pause()
    {
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
}
