class Category
{
    public string Name;
    public List<Product> Products = new List<Product>();
    public List<Category> SubCategories = new List<Category>();

    public Category(string name)
    {
        Name = name;
    }

    //сколько товаров в этой ветке
    public int CountProducts()
    {
        int count = Products.Count;
        foreach (Category child in SubCategories)
        {
            count += child.CountProducts();
        }
        return count;
    }

    //все товары этой ветки
    public List<Product> GetAllProducts()
    {
        List<Product> all = new List<Product>(Products);
        foreach (Category child in SubCategories)
        {
            all.AddRange(child.GetAllProducts());
        }
        return all;
    }

    //вывод дерева
    public void PrintTree(int level)
    {
        Console.WriteLine($"{new string(' ', level * 2)}- {Name} (товаров: {CountProducts()})");
        foreach (Category child in SubCategories)
        {
            child.PrintTree(level + 1);
        }
    }

    //вывод дерева с товарами

    public void PrintTreeFull(int level)
    {
        string space = new string(' ', level * 2);

        Console.WriteLine(space + "- " + Name + " (товаров: " + CountProducts() + ")");

        foreach (Product p in Products)
        {
            Console.WriteLine(space + "    * " + p.Name + " - " + p.Price + " руб.");
        }

        foreach (Category child in SubCategories)
        {
            child.PrintTreeFull(level + 1);
        }
    }
}