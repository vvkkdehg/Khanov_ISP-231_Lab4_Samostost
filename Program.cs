//Самостоятельные задания
using System.ComponentModel;
Console.WriteLine("Задание 1:");
//Задание 1. Создание массива
string[] massiv = {"sword", "shield", "potion", "sword", "potion", "potion"};
foreach (var i in massiv)
{
    Console.Write(i + ' ');
}
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("Задание 2:");
//Задание 2. Подсчет очков игроков
int[] massiv1 = {10, 20, 15, 30, 25};
int sum = 0;
foreach (var i in massiv1)
{
    sum += i;
}
Console.WriteLine($"Общее количество очков: {sum}");
Console.WriteLine();

Console.WriteLine("Задание 3:");
//Задание 3. Поиск максимального элемента
int[] massiv2 = { 1, 3, 7, 2, 5 };
int max = 0;
foreach (var i in massiv2)
{
    if (i >= max)
    {
        max = i;
    }
}
Console.WriteLine($"Максимальный элемент массива: {max}");
Console.WriteLine();

Console.WriteLine("Задание 4:");
//Задание 4. Подсчет четных и нечетных чисел
int[] massiv3 = { 1, 3, 7, 2, 5, 4, 12, 13, 54};
int chet = 0;
int nechet = 0;
foreach (var i in massiv3)
{
    if (i % 2 == 0)
    {
        chet++;
    }
    else
    {
        nechet++;
    }
}
Console.WriteLine($"Количество четных чисел: {chet}");
Console.WriteLine($"Количество нечетных чисел: {nechet}");
Console.WriteLine();

Console.WriteLine("Задание 5:");
//Задание 5. Поиск самого быстрого времени прохождения уровня
int[] massiv4 = { 120, 95, 110, 105, 100 };
int min = massiv4[0];
foreach (var i in massiv4)
{
    if (i <= min)
    {
        min = i;
    }
}
Console.WriteLine($"Самое быстрое время: {min} секунд");
Console.WriteLine();

Console.WriteLine("Задание 6:");
//Задание 6. Подсчет количества побед и поражений
string[] massiv5 = { "win", "loss", "win", "win", "loss" };
int pob = 0;
int porazh = 0;
foreach (var i in massiv5)
{
    if (i.ToLower() == "win")
    {
        pob++;
    }
    else
    {
        porazh++;
    }
}
Console.WriteLine($"{pob} победы и {porazh} поражения");
Console.WriteLine();

Console.WriteLine("Задание 7:");
//Задание 7. Среднее количество очков за игру
int[] massiv6 = { 15, 20, 25, 30, 10 };
int s = 0;
int k = 0;
foreach (var i in massiv6)
{
    s += i;
    k++;
}
Console.WriteLine($"Среднее количество очков: {s/k}");
Console.WriteLine();

Console.WriteLine("Задание 8:");
//Задание 8. Замена зелья у Геральта
List<string> zelya = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
foreach (var i in zelya)
{
    Console.Write($"{i} ");
}
Console.WriteLine();

for (int i = 0; i < zelya.Count; i++)
{
    if (zelya[i] == "Ласточка")
    {
        zelya[i] = "Кошка";
    }
}
foreach (var i in zelya)
{
    Console.Write($"{i} ");
}
Console.WriteLine();
Console.WriteLine();

Console.WriteLine("Задание 9:");
//Задание 9. Mass Effect 2: Последняя миссия
List<string> comp = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
List<string> role = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];
for (int i = 0; i < comp.Count; i++)
{
    Console.WriteLine($"{role[i]}: {comp[i]}");
}