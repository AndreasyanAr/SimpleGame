Dictionary<int, int> boombes = new Dictionary<int, int>();

// Правильная инициализация словаря
for (int i = 0; i < 4; i++) 
{
    boombes.Add(i, 0);
}

// Проверка наличия ключа (3 способа)

// 1. Самый правильный способ (TryGetValue)
if (boombes.TryGetValue(2, out int value))
{
    // Действие если ключ есть
    Console.WriteLine($"Ключ 4 найден, значение: {value}");
}
else
{
    Console.WriteLine("Ключ 4 не найден");
}

// 2. Через ContainsKey
if (boombes.ContainsKey(4))
{
    // Действие если ключ есть
    Console.WriteLine(2);
}

// 3. Через оператор in (C# 7.0+)
if (boombes.ContainsKey(4)) // Аналог "if (4 in boombes)"
{
    Console.WriteLine(1);
}