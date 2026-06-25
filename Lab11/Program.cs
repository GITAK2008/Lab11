using System;
using System.Linq;

Console.WriteLine("========== ЗАДАНИЕ 1 ==========\n");

// --- Генерация массива вещественных чисел ---
Random random = new Random();
List<double> numbers = Enumerable.Range(0, 15)
    .Select(_ => Math.Round(random.NextDouble() * 100 - 50, 2)) // от -50 до 50
    .ToList();

Console.WriteLine("Исходный массив:");
numbers.ForEach(n => Console.Write($"{n} "));
Console.WriteLine("\n");

// Ввод индексов k1 и k2
Console.Write("Введите k1 (0-14): ");
int k1 = int.Parse(Console.ReadLine()!);
Console.Write("Введите k2 (0-14): ");
int k2 = int.Parse(Console.ReadLine()!);

// а) Из положительных вычесть элемент k1, из остальных — элемент k2
double elemK1 = numbers[k1];
double elemK2 = numbers[k2];

List<double> resultA = numbers
    .Select(n => n > 0 ? n - elemK1 : n - elemK2)
    .ToList();

Console.WriteLine($"\nа) Результат (вычитаем {elemK1} из положительных, {elemK2} из остальных):");
resultA.ForEach(n => Console.Write($"{n:F2} "));
Console.WriteLine("\n");

// б) Нечётные номера (индексы 0,2,4...) увеличить на 1, чётные номера (индексы 1,3,5...) — уменьшить на 1
// Индексация с 0: чётный индекс = нечётный номер элемента, нечётный индекс = чётный номер элемента
List<double> resultB = numbers
    .Select((n, index) => index % 2 == 0 ? n + 1 : n - 1)
    .ToList();

Console.WriteLine("б) Результат (нечётные номера +1, чётные номера -1):");
resultB.ForEach(n => Console.Write($"{n:F2} "));
Console.WriteLine("\n");

Console.WriteLine("========== ЗАДАНИЕ 2 ==========\n");

// --- Генерация 15 учеников, рост по убыванию ---
List<Student> students = new List<Student>();
int currentHeight = 190;

for (int i = 0; i < 15; i++)
{
    currentHeight -= random.Next(2, 6); // убывание с шагом 2-5 см
    students.Add(new Student($"Фамилия_{i + 1}", currentHeight));
}

Console.WriteLine("Список учеников (по убыванию роста):");
students.ForEach(s => Console.WriteLine($"{s.Surname}: {s.Height} см"));
Console.WriteLine();

// Ввод роста новенького
Console.Write("Введите рост новенького (между мин и макс): ");
int newHeight = int.Parse(Console.ReadLine()!);
Student newStudent = new Student("Новенький", newHeight);
Console.WriteLine();

// а) Фамилии всех учеников, рост которых МЕНЬШЕ роста новенького
// Условный оператор НЕ использовать
List<string> shorterStudents = students
    .Where(s => s.Height < newHeight)
    .Select(s => s.Surname)
    .ToList();

Console.WriteLine("а) Ученики ниже новенького:");
shorterStudents.ForEach(s => Console.WriteLine(s));
Console.WriteLine();

// б) Фамилия ученика, ПОСЛЕ которого записать новенького
// При убывании: первый ученик с ростом < новенького стоит ПОСЛЕ позиции вставки
// Условный оператор НЕ использовать
string? insertAfter = students
    .Where(s => s.Height < newHeight)
    .Select(s => s.Surname)
    .FirstOrDefault();

Console.WriteLine($"б) Вставить новенького после: {insertAfter ?? "в начало списка (новенький самый высокий)"}");
Console.WriteLine();

// в) Фамилия ученика, рост которого меньше всего отличается от новенького
string closestStudent = students
    .OrderBy(s => Math.Abs(s.Height - newHeight))
    .Select(s => s.Surname)
    .First();

Console.WriteLine($"в) Ближайший по росту: {closestStudent}");

// Демонстрация: вставка новенького в список с сохранением порядка
List<Student> updatedList = students
    .Append(newStudent)
    .OrderByDescending(s => s.Height)
    .ToList();

Console.WriteLine("\nОбновлённый список:");
updatedList.ForEach(s => Console.WriteLine($"{s.Surname}: {s.Height} см"));

// --- Классы ---
record class Student(string Surname, int Height);