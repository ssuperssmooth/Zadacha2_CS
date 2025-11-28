using System;
public struct ComplexNumber
{
    public double Real { get; set; }
    public double Imaginary { get; set; }
    public ComplexNumber(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }
    public void Add(ComplexNumber other)
    {
        Real += other.Real;
        Imaginary += other.Imaginary;
    }
    public void Subtract(ComplexNumber other)
    {
        Real -= other.Real;
        Imaginary -= other.Imaginary;
    }
    public void Multiply(ComplexNumber other)
    {
        double realPart = Real * other.Real - Imaginary * other.Imaginary;
        double imaginaryPart = Real * other.Imaginary + Imaginary * other.Real;
        Real = realPart;
        Imaginary = imaginaryPart;
    }
    public void Divide(ComplexNumber other)
    {
        if (other.Real == 0 && other.Imaginary == 0)
        {
            throw new DivideByZeroException("Деление на нулевое комплексное число!");
        }

        double denominator = other.Real * other.Real + other.Imaginary * other.Imaginary;
        double realPart = (Real * other.Real + Imaginary * other.Imaginary) / denominator;
        double imaginaryPart = (Imaginary * other.Real - Real * other.Imaginary) / denominator;
        Real = realPart;
        Imaginary = imaginaryPart;
    }
    public double GetMagnitude()
    {
        return Math.Sqrt(Real * Real + Imaginary * Imaginary);
    }
    public double GetArgument()
    {
        if (Real == 0 && Imaginary == 0)
            return 0;

        return Math.Atan2(Imaginary, Real);
    }
    public double GetRealPart()
    {
        return Real;
    }
    public double GetImaginaryPart()
    {
        return Imaginary;
    }
    public void Print()
    {
        if (Imaginary >= 0)
            Console.WriteLine($"{Real} + {Imaginary}i");
        else
            Console.WriteLine($"{Real} - {-Imaginary}i");
    }
    public override string ToString()
    {
        if (Imaginary >= 0)
            return $"{Real} + {Imaginary}i";
        else
            return $"{Real} - {-Imaginary}i";
    }
}

class Program
{
    static void Main(string[] args)
    {
        ComplexNumber number = new ComplexNumber(0, 0); // Начальное значение 0
        bool exitProgram = false;

        Console.WriteLine("Программа для работы с комплексными числами");
        Console.WriteLine("Текущее число: " + number);

        while (!exitProgram)
        {
            DisplayMenu();
            Console.Write("Выберите команду: ");
            char command = Console.ReadKey().KeyChar;
            Console.WriteLine();

            try
            {
                switch (command)
                {
                    case '1': 
                        CreateNewComplexNumber(ref number);
                        break;

                    case '2': 
                        PerformOperation(ref number, "сложения", (ref ComplexNumber num, ComplexNumber other) => num.Add(other));
                        break;

                    case '3': 
                        PerformOperation(ref number, "вычитания", (ref ComplexNumber num, ComplexNumber other) => num.Subtract(other));
                        break;

                    case '4': 
                        PerformOperation(ref number, "умножения", (ref ComplexNumber num, ComplexNumber other) => num.Multiply(other));
                        break;

                    case '5': 
                        PerformOperation(ref number, "деления", (ref ComplexNumber num, ComplexNumber other) => num.Divide(other));
                        break;

                    case '6': 
                        Console.WriteLine($"Модуль комплексного числа: {number.GetMagnitude():F4}");
                        break;

                    case '7': 
                        double argument = number.GetArgument();
                        Console.WriteLine($"Аргумент комплексного числа: {argument:F4} радиан ({argument * 180 / Math.PI:F2} градусов)");
                        break;

                    case '8': 
                        Console.WriteLine($"Вещественная часть: {number.GetRealPart()}");
                        break;

                    case '9': 
                        Console.WriteLine($"Мнимая часть: {number.GetImaginaryPart()}");
                        break;

                    case 'p': 
                    case 'P':
                        Console.Write("Текущее комплексное число: ");
                        number.Print();
                        break;

                    case 'q': 
                    case 'Q':
                        exitProgram = true;
                        Console.WriteLine("Выход из программы...");
                        break;

                    default:
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine();
        }
    }
    static void DisplayMenu()
    {
        Console.WriteLine("=== Меню ===");
        Console.WriteLine("1 - Создать новое комплексное число");
        Console.WriteLine("2 - Сложение");
        Console.WriteLine("3 - Вычитание");
        Console.WriteLine("4 - Умножение");
        Console.WriteLine("5 - Деление");
        Console.WriteLine("6 - Модуль");
        Console.WriteLine("7 - Аргумент");
        Console.WriteLine("8 - Вещественная часть");
        Console.WriteLine("9 - Мнимая часть");
        Console.WriteLine("P - Вывод текущего числа");
        Console.WriteLine("Q - Выход");
        Console.WriteLine("============");
    }
    static void CreateNewComplexNumber(ref ComplexNumber number)
    {
        Console.Write("Введите вещественную часть: ");
        double real = GetDoubleInput();

        Console.Write("Введите мнимую часть: ");
        double imaginary = GetDoubleInput();

        number = new ComplexNumber(real, imaginary);
        Console.WriteLine($"Создано новое комплексное число: {number}");
    }
    static void PerformOperation(ref ComplexNumber number, string operationName, ActionRefComplex operation)
    {
        Console.WriteLine($"Операция {operationName}");
        Console.Write("Текущее число: ");
        number.Print();

        Console.Write("Введите вещественную часть второго числа: ");
        double real = GetDoubleInput();

        Console.Write("Введите мнимую часть второго числа: ");
        double imaginary = GetDoubleInput();

        ComplexNumber other = new ComplexNumber(real, imaginary);
        operation(ref number, other);

        Console.Write($"Результат {operationName}: ");
        number.Print();
    }
    static double GetDoubleInput()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (double.TryParse(input, out double result))
            {
                return result;
            }
            Console.Write("Некорректный ввод. Пожалуйста, введите число: ");
        }
    }
}

// Делегат для операций с комплексными числами
delegate void ActionRefComplex(ref ComplexNumber number, ComplexNumber other);