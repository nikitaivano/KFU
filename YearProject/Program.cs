class Program
{
    static void Main()
    {
        Category CreateCatalog()
        {
            Category catalog = new Category("Каталог");
            Category electronics = new Category("Электроника");
            Category laptops = new Category("Ноутбуки");
            Category phones = new Category("Смартфоны");
            Category accessories = new Category("Аксессуары");
            Category books = new Category("Книги");
            Category cars = new Category("Машины");

            catalog.SubCategories.Add(electronics);
            catalog.SubCategories.Add(books);
            catalog.SubCategories.Add(cars);
            electronics.SubCategories.Add(laptops);
            electronics.SubCategories.Add(phones);
            electronics.SubCategories.Add(accessories);
            

            laptops.Products.Add(new Product("Ноутбук Lenovo", 55000));
            laptops.Products.Add(new Product("Ноутбук ASUS", 62000));
            phones.Products.Add(new Product("Смартфон Телефон Samsung", 38000));
            phones.Products.Add(new Product("Смартфон Телефон Xiaomi", 17000));
            books.Products.Add(new Product("Книга по C#", 900));
            books.Products.Add(new Product("Война и мир. Толстой", 900));
            cars.Products.Add(new Product("BMW X5 E70", 1500000));
            cars.Products.Add(new Product("Xiaomi YU7 GT, 2026", 15000000));
            return catalog;
        }

        Category catalog = CreateCatalog();

        while (true)
        {

            Console.WriteLine();
            Console.WriteLine("1 - Дерево категорий");
            Console.WriteLine("2 - Поиск товара по названию");
            Console.WriteLine("3 - Фильтр по цене");
            Console.WriteLine("0 - Выход");
            Console.Write("Выбор: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                catalog.PrintTree(0);
            }
            else if (choice == "2")
            {
                Console.Write("Часть названия: ");
                string part = Console.ReadLine();
                List<Product> found = ProductFilter.SearchByName(catalog.GetAllProducts(), part);
                InputHelper.PrintProducts(found);
            }
            else if (choice == "3")
            {
                decimal min = InputHelper.ReadNumber("Цена от: ");
                decimal max = InputHelper.ReadNumber("Цена до: ");
                List<Product> filtered = ProductFilter.FilterByPrice(catalog.GetAllProducts(), min, max);
                InputHelper.PrintProducts(filtered);
                Console.WriteLine($"Общая стоимость: {ProductFilter.SumPrice(filtered)} руб.");
            }
            else if (choice == "0")
            {
                break;
            }
            else
            {
                Console.WriteLine("Ошибка. Не существует такого пункта");
            }
        }
    }
}