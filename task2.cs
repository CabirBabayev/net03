int[] numbers = { 12, 5, 8, 17, 20, 3, 14, 9, 6, 11 };
Console.WriteLine("Элементы массива:");
foreach (int num in numbers)
{
    Console.Write(num + " ");
}
int cetcis = 0;
int necetcis = 0;
foreach (int num in numbers)
{
    if (num % 2 == 0)
    {
        cetcis++;
    }
    else
    {
        necetcis++;
    }
}
Console.WriteLine($"\nСумма элементов: {numbers.Sum()}");
Console.WriteLine($"Среднее арифметическое: {numbers.Average()}");
Console.WriteLine($"Минимальный элемент: {numbers.Min()}");
Console.WriteLine($"Максимальный элемент: {numbers.Max()}");
Console.WriteLine($"Количество чётных чисел: {cetcis}");
Console.WriteLine($"Количество нечётных чисел: {necetcis}");