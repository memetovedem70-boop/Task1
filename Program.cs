// число через TryParse
Console.Write("Введите целое число: ");
string? input = Console.ReadLine();
if (int.TryParse(input, out int number))
{
    string sign = number > 0 ? "положительное" : number < 0 ? "отрицательное" : "ноль";
    string parity = IsEven(number) ? "чётное" : "нечётное";
    Console.WriteLine($"{number}: {sign}, {parity}");
}
else
{
    Console.WriteLine("Ошибка: это не целое число.");
}

// Тесты из слайдов
foreach (int n in new int[] { 0, -3, -4, 12 })
    Console.WriteLine($"IsEven({n}) = {IsEven(n)}");

foreach (int n in new int[] { 0, 7, 1221, 120, 123, -5 })
    Console.WriteLine(n < 0 ? $"{n}: отрицательное, отклонено" : $"IsPalindrome({n}) = {IsPalindrome(n)}");

foreach (int n in new int[] { 0, 9, 153, 370, 9474, 154, -1 })
    Console.WriteLine(n < 0 ? $"{n}: отрицательное, отклонено" : $"IsArmstrong({n}) = {IsArmstrong(n)}");

// Расширение: пишет результаты в файл и читает обратно
int[] history = { 7, 120, 153, 1221 };
try
{
    using (StreamWriter writer = new StreamWriter("results.txt"))
    {
        foreach (int n in history)
            writer.WriteLine($"{n}: палиндром = {IsPalindrome(n)}, Армстронг = {IsArmstrong(n)}");
    }
    foreach (string line in File.ReadAllLines("results.txt"))
        Console.WriteLine(line);
}
catch (IOException ex)
{
    Console.WriteLine("Ошибка файла: " + ex.Message);
}

// Чётное, если остаток от деления на 2 равен 0
static bool IsEven(int number)
{
    return number % 2 == 0;
}

// Сравнивнение символов с двух концов строки
static bool IsPalindrome(int number)
{
    string s = number.ToString();
    for (int i = 0; i < s.Length / 2; i++)
    {
        if (s[i] != s[s.Length - 1 - i])
            return false;
    }
    return true;
}

// Сумма цифр в степени k (k = количество цифр) равна самому числу?
static bool IsArmstrong(int number)
{
    string s = number.ToString();
    int k = s.Length;
    long sum = 0;
    foreach (char c in s)
    {
        int digit = c - '0';   // символ '5' -> число 5
        long power = 1;
        for (int i = 0; i < k; i++)
            power *= digit;    // степень через умножение
        sum += power;
    }
    return sum == number;
}
