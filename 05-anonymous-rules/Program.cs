List<int> readings = new List<int> { 12, 88, 41, 93, 55, 7, 24, 36 };

PrintMatching(readings, n => n > 50);
Console.WriteLine("------------------------------");
PrintMatching(readings, n => n % 2 == 0);
Console.WriteLine("------------------------------");
PrintMatching(readings, n => n >= 20 && n <= 40);

static void PrintMatching(List<int> values, Func<int, bool> condition)
{
    foreach (int value in values)
    {
        if (condition(value))
        {
            Console.WriteLine(value);
        }
    }
}
