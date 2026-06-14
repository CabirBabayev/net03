int[] numbers = { 12, 5, 8, 17, 20, 3, 14, 9, 6, 11 };
Console.WriteLine("Элементы массива:");
int sum = 0;
int min = numbers[0];
int max = numbers[0];
int cotcis = 0;
int necotcis = 0;
for (int i = 0; i < numbers.Length; i++)
{
    Console.Write(numbers[i] + " ");
    sum += numbers[i];
    if (numbers[i] < min)
    {
        min = numbers[i];
    }
    if (numbers[i] > max)
    {
        max = numbers[i];
    }
    if (numbers[i] % 2 == 0)
    {
        cotcis++;
    }
    else
    {
        necotcis++;
    }
}
double sredarif = Convert.ToDouble(sum) / numbers.Length;
Console.WriteLine($"\nСреднее арифметическое: {sredarif}");
Console.WriteLine($"Минимальный элемент: {min}");
Console.WriteLine($"Максимальный элемент: {max}");
Console.WriteLine($"Количество чётных чисел: {cotcis}");
Console.WriteLine($"Количество нечётных чисел: {necotcis}");