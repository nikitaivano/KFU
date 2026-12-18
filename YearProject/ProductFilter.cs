static class ProductFilter
{
    // Поиск по набору букв
    public static List<Product> SearchByName(List<Product> products, string part)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in products)
        {
            if (p.Name.Contains(part, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(p);
            }
        }
        return result;
    }

    // Фильтр по цене от - до
    public static List<Product> FilterByPrice(List<Product> products, decimal min, decimal max)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in products)
        {
            if (p.Price >= min && p.Price <= max)
            {
                result.Add(p);
            }
        }
        return result;
    }

    // Сумма ценников
    public static decimal SumPrice(List<Product> products)
    {
        decimal sum = 0;
        foreach (Product p in products)
        {
            sum += p.Price;
        }
        return sum;
    }
}