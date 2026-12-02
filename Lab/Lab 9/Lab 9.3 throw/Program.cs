//1
static void CheckAge(int age)
{
    if (age < 0)
    {
        throw new ArgumentOutOfRangeException(nameof(age), "Возраст не может быть отрицательным.");
    }
}


//2

static void Transfer(decimal balance, decimal amount)
{
    if (amount <= 0)
    {
        throw new ArgumentException("Сумма должна быть больше нуля.");
    }

    if (amount > balance)
    {
        throw new InvalidOperationException("Недостаточно средств.");
    }
}

//3


try
{
    try
    {
        Transfer(1000, 1500); // Вызов метода из Задачи 2
    }
    catch (Exception ex)
    {
        Console.WriteLine("Внутренний catch: " + ex.Message);
        throw; // Повторно выбрасываем исключение
    }
}
catch (Exception ex)
{
    Console.WriteLine("Внешний catch: " + ex.Message);
}