using CustomDataStructures;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

static void PrintList(DoubleLinkedList list, string label)
{
    Console.Write($"{label} [{list.Count} елементів]: ");
    Console.WriteLine(string.Join(", ", list));
}

static void Separator(string title)
{
    Console.WriteLine();
    Console.WriteLine(new string('=', 60));
    Console.WriteLine($"  {title}");
    Console.WriteLine(new string('=', 60));
}

var list = new DoubleLinkedList();
var values = new double[] { 3.5, -1.2, 8.0, 2.7, 15.4, -4.8, 6.1, 11.0, 0.3, 9.9 };

Console.WriteLine("Лабораторна робота №7 - Double Linked Lists");

Console.WriteLine("\nДодаємо елементи через Prepend (у зворотному порядку масиву):");
for (var i = values.Length - 1; i >= 0; i--)
{
    list.Prepend(values[i]);
}

PrintList(list, "Початковий список");

Separator("Метод 1 - Знайти перше входження елементу меншого за середнє значення");
var sum = 0.0;
foreach (var v in list) sum += v;
var avg = sum / list.Count;
Console.WriteLine($"Середнє значення: {avg:F4}");

var belowAvg = list.FindFirstBelowAverage();
if (belowAvg is not null)
    Console.WriteLine($"Перший елемент менший середнього: {belowAvg.Value}");
else
    Console.WriteLine("Такого елементу не знайдено.");

Separator("Метод 2 - Знайти суму елементів, які розташовані після максимального елементу");
var maxVal = double.MinValue;
foreach (var v in list) if (v > maxVal) maxVal = v;
Console.WriteLine($"Максимальний елемент: {maxVal}");
Console.WriteLine($"Сума після максимального: {list.SumAfterMaximum():F4}");

Separator("Метод 3 - Отримати новий список зі значень елементів більших за задане значення");
const double threshold = 5.0;
Console.WriteLine($"Порогове значення: {threshold}");
var filtered = list.FilterGreaterThan(threshold);
PrintList(list, "Оригінальний список");
PrintList(filtered, "Відфільтрований список");

Separator("Метод 4 - Видалити елементи, які розташовані до максимального елементу");
PrintList(list, "До видалення");
list.RemoveBeforeMaximum();
PrintList(list, "Після видалення");

Separator("Базові операції - Індексатор та RemoveAt");
Console.WriteLine($"Елемент за індексом [0]: {list[0]}");
Console.WriteLine($"Елемент за індексом [1]: {list[1]}");

Console.WriteLine($"\nВидаляємо елемент за індексом 1 (значення: {list[1]})...");
list.RemoveAt(1);
PrintList(list, "Після RemoveAt(1)");

Console.WriteLine($"\nВидаляємо елемент за індексом 0 (значення: {list[0]})...");
list.RemoveAt(0);
PrintList(list, "Після RemoveAt(0)");

Console.WriteLine("\nКінець роботи програми");
Console.ReadKey();