/*

try
{
    Console.Write("Первое число: ");
    int a = int.Parse(Console.ReadLine());

    Console.Write("Второе число: ");
    int b = int.Parse(Console.ReadLine());

    Console.WriteLine("Результат: " + (a / b));
}
catch
{
    Console.WriteLine("Ошибка: введите числа (и не делите на ноль)!");
}
finally
{
    Console.WriteLine("Завершение.");
}

*/


int number;

while (true)
{
    Console.Write("Введите число: ");
    string input = Console.ReadLine();

    if (int.TryParse(input, out number))
    {
        break;
    }
    Console.WriteLine("Это не число. Попробуйте еще раз.");
}

Console.WriteLine("Успех! Вы ввели число: " + number);