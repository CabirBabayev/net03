int[] numbers = { 5, -3, 0, 12, -7, 8, 15, 0, -1, 4, 9, -10, 6, 2, -5 };
Console.WriteLine("Исходный массив:");
foreach (int num in numbers)
{
    Console.Write(num + " ");
}
int poscount = 0;
int negcount = 0;
int zerocount = 0;
for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] > 0)
    {
        poscount++;
    }
    else if (numbers[i] < 0)
    {
        negcount++;
        numbers[i] = 0;
    }
    else
    {
        zerocount++;
    }
}
Console.WriteLine($"\nКоличество положительных: {poscount}");
Console.WriteLine($"Количество отрицательных: {negcount}");
Console.WriteLine($"Количество нулевых: {zerocount}");
Console.WriteLine($"Максимальный элемент: {numbers.Max()}");
Console.WriteLine($"Индекс первого максимального элемента: {Array.IndexOf(numbers, numbers.Max())}");
Console.WriteLine("Массив после изменений:");
foreach (int num in numbers)
{
    Console.Write(num + " ");
}