// // Задание 1.1
// string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

// for (int i = days.Length - 1; i >= 0; i--)
// {
//     Console.WriteLine($"{i}: {days[i]}");
// }

// // Задание 1.2
// double[] temps = { -4.5, -1.0, 0.5, 3.2, -2.8, 1.4, -0.5 };

// foreach (double t in temps)
// {
//     Console.Write(t + " ");
// }
// Console.WriteLine();



// // Задание 2
// int[] prices = { 120, 45, 300, 80, 15, 210 };
// int sum = 0;
// int expensiveCount = 0;

// foreach (int price in prices)
// {
//     sum += price;
//     if (price > 100)
//     {
//         expensiveCount++;
//     }
// }

// double average = (double)sum / prices.Length;
// Console.WriteLine($"Сумма: {sum}, средняя цена: {average}, дороже 100: {expensiveCount}");




// // Задание 3
// int[] prices = { 120, 45, 300, 80, 15, 210 };
// int min = prices[0];
// int maxIndex = 0;

// for (int i = 1; i < prices.Length; i++)
// {
//     if (prices[i] < min)
//     {
//         min = prices[i];
//     }
//     if (prices[i] > prices[maxIndex])
//     {
//         maxIndex = i;
//     }
// }

// Console.WriteLine($"Минимум: {min}, индекс самого дорогого: {maxIndex}");



// Задание 4
int[] balance = { 100, -50, 20, -5, 0, 75 };

for (int i = 0; i < balance.Length; i++)
{
    if (balance[i] < 0)
    {
        balance[i] = 0;
    }
}

foreach (int b in balance)
{
    Console.Write(b + " ");
}
Console.WriteLine();