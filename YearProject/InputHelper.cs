static class InputHelper
{
    // Ввод числа с проверкой до победного
    public static decimal ReadNumber(string text)
    {
        while (true)
        {
            Console.Write(text);
            if (decimal.TryParse(Console.ReadLine(), out decimal number) && number >= 0)
            {
                return number;
            }
            Console.WriteLine("Ошибка: введите число");
        }
    }

    public static void PrintProducts(List<Product> products)
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Ничего не найдено.");
            return;
        }
        foreach (Product p in products)
        {
            Console.WriteLine($"{p.Name} - {p.Price} руб.");
        }
    }
}