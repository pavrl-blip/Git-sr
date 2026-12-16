// version 1.0.0
using System;

class App {
    static int Subtract(int a, int b) {
        return a - b;
    }

    static void Main() {
        Console.WriteLine("Калькулятор v2.0-FINAL");

        Console.Write("Первое число: ");
        if (!int.TryParse(Console.ReadLine(), out int a)) {
            Console.WriteLine("Это не целое число");
            return;
        }

        Console.Write("Второе число: ");
        if (!int.TryParse(Console.ReadLine(), out int b)) {
            Console.WriteLine("Это не целое число");
            return;
        }

        Console.Write("Операция (+, -, *): ");
        var op = Console.ReadLine();

        switch (op) {
            case "+":
                Console.WriteLine("Сумма: " + (a + b));
                break;
            case "-":
                Console.WriteLine("Разность: " + Subtract(a, b));
                break;
            case "*":
                Console.WriteLine("Произведение: " + (a * b));
                break;
            default:
                Console.WriteLine("Неизвестная операция");
                break;
        }
    }
}