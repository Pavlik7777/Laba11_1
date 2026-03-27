//Лабораторная работа №11
//Вариант 11.49
//Linq to Object.
//1
Random rand = new Random();
double[] mas = new double[10];
Console.Write("Массив: ");
mas = mas.Select(i => i + rand.Next(-5, 5)).ToArray();
foreach (int i in mas) Console.Write(i + " ");
Console.WriteLine();
Console.Write("Введите первое число m1:");
double m1 = double.Parse(Console.ReadLine()!);
Console.Write("Введите первое число m2:");
double m2 = double.Parse(Console.ReadLine()!);
mas = mas.Select(x => x < 0 ? x + m1 : x + m2).ToArray();
Console.WriteLine("Ко всем отрицательный числам прибавлен элемент m1, к остальным прибавляем элемент m2:");
foreach (int i in mas) Console.Write(i + " ");
Console.WriteLine();
//2
mas = mas.Select(x => x % 2 == 0 ? x * 2 : x - 1).ToArray();
Console.WriteLine("Все четные элементы умножены на 2, у нечетных отнимается 1:");
foreach (int i in mas) Console.Write(i + " ");
Console.WriteLine();