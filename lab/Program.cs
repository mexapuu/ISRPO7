// Задание 1.1
string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

for (int i = days.Length - 1; i >= 0; i--)
{
    Console.WriteLine($"{i}: {days[i]}");
}

// Задание 1.2
double[] temps = { -4.5, -1.0, 0.5, 3.2, -2.8, 1.4, -0.5 };

foreach (double t in temps)
{
    Console.Write(t + " ");
}
Console.WriteLine();