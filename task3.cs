int[] numbers = { 5, -3, 0, 12, -7, 8, 15, 0, -1, 4, 9, -10, 6, 2, -5 };
Console.WriteLine("Исходный массив:");
for (int i = 0; i < numbers.Length; i++)
{
    Console.Write(numbers[i] + " ");
}
int poscount = 0;
int negcount = 0;
int zerocount = 0;
int max = numbers[0];
int maxindex = 0;
for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] > 0)
    {
        poscount++;
    }
    else if (numbers[i] < 0)
    {
        negcount++;
    }
    else
    {
        zerocount++;
    }
    if (numbers[i] > max)
    {
        max = numbers[i];
        maxindex = i;
    }
    if (numbers[i] < 0)
    {
        numbers[i] = 0;
    }
}
Console.WriteLine($"\nКоличество положительных: {poscount}");
Console.WriteLine($"Количество отрицательных: {negcount}");
Console.WriteLine($"Количество нулей: {zerocount}");
Console.WriteLine($"Индекс первого максимального элемента: {maxindex}");
Console.WriteLine("Массив после изменений:");
for (int i = 0; i < numbers.Length; i++)
{
    Console.Write(numbers[i] + " ");
}