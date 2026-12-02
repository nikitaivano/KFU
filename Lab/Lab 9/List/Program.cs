
/*
var spisok = new List<int> { 1, 2, 3, 4, 5 };
spisok.Add(6);
spisok.Remove(3);
Console.WriteLine("Итоговый список: " + string.Join(", ", spisok));
Console.WriteLine("Размер списка: " + spisok.Count);
*/


/*
List<string> names = new List<string>();
while (true)
{
    Console.Write("Введите имя (или 'stop' для завершения): ");
    string input = Console.ReadLine();
    if (input == "stop")
    {
        break;
    }
    names.Add(input);
}
Console.WriteLine("Сохраненные имена:");
foreach (string name in names)
{
    Console.WriteLine(name);
}
*/


List<int> grades = new List<int> { 5, 5, 5, 4, 3, 5, 5, 5 };

double average = grades.Average(); 
int max = grades.Max();            
int min = grades.Min();            

Console.WriteLine("Среднее: " + average);
Console.WriteLine("Макс: " + max);
Console.WriteLine("Мин: " + min);