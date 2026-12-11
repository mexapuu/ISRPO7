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



// // Задание 4
// int[] balance = { 100, -50, 20, -5, 0, 75 };

// for (int i = 0; i < balance.Length; i++)
// {
//     if (balance[i] < 0)
//     {
//         balance[i] = 0;
//     }
// }

// foreach (int b in balance)
// {
//     Console.Write(b + " ");
// }
// Console.WriteLine();




// // Задание 5
// int[] nums = new int[5];
// int evenCount = 0;

// for (int i = 0; i < nums.Length; i++)
// {
//     Console.Write($"Введите число {i + 1}: ");
//     nums[i] = int.Parse(Console.ReadLine()!);
//     if (nums[i] % 2 == 0)
//     {
//         evenCount++;
//     }
// }

// Console.Write("В обратном порядке: ");
// for (int i = nums.Length - 1; i >= 0; i--)
// {
//     Console.Write(nums[i] + " ");
// }
// Console.WriteLine($"\nЧётных чисел: {evenCount}");

// // Задание 6
// string[] names = { "Анна", "Игорь", "Мария", "Олег", "Ольга" };
// Console.Write("Введите имя для поиска: ");
// string searchName = Console.ReadLine()!;
// int foundIndex = -1;

// for (int i = 0; i < names.Length; i++)
// {
//     if (names[i] == searchName)
//     {
//         foundIndex = i;
//         break;
//     }
// }

// if (foundIndex != -1)
// {
//     Console.WriteLine($"Позиция в массиве: {foundIndex}");
// }
// else
// {
//     Console.WriteLine("Не найдено");
// }




// Итоговая задача. «Журнал оценок»
int[] grades = { 5, 4, 5, 3, 5, 4, 2, 5 };

Console.Write("Все оценки: ");
foreach (int g in grades)
{
    Console.Write(g + " ");
}
Console.WriteLine();

int gradesSum = 0;
int maxGrade = grades[0];
int minGrade = grades[0];
int twos = 0;
int fives = 0;

foreach (int g in grades)
{
    gradesSum += g;
    if (g > maxGrade) maxGrade = g;
    if (g < minGrade) minGrade = g;
    if (g == 2) twos++;
    if (g == 5) fives++;
}

double avgGrade = (double)gradesSum / grades.Length;
Console.WriteLine($"Средняя оценка: {avgGrade:F2}");
Console.WriteLine($"Наибольшая: {maxGrade}, наименьшая: {minGrade}");
Console.WriteLine($"Двоек: {twos}, пятёрок: {fives}");

if (avgGrade >= 4.5)
{
    Console.WriteLine("Отличник");
}
else if (avgGrade >= 3.5)
{
    Console.WriteLine("Хорошист");
}
else
{
    Console.WriteLine("Есть над чем поработать");
}

// Дополнительное задание
int[] arr = { 1, 2, 3, 4, 5, 6 };

for (int i = 0; i < arr.Length / 2; i++)
{
    int temp = arr[i];
    arr[i] = arr[arr.Length - 1 - i];
    arr[arr.Length - 1 - i] = temp;
}

foreach (int x in arr)
{
    Console.Write(x + " ");
}
Console.WriteLine();