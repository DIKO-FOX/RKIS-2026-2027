Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Работу выполнил Дмитрий Короткий, группа 2122.");

Console.Write("Введите имя: ");
string? firstName = Console.ReadLine()?.Trim();
Console.Write("Введите фамилию: ");
string? lastName = Console.ReadLine()?.Trim();

if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
{
    Console.WriteLine("Введите имя и фамилию.");
    return;
}

int currentYear = DateTime.Now.Year;
int birthYear;
while (true)
{
    Console.Write("Введите год рождения: ");
    string? input = Console.ReadLine();
    if (input == null) return;
    if (int.TryParse(input, out birthYear) && birthYear > 0 && birthYear <= currentYear)
        break;
    Console.WriteLine("Проверьте год рождения.");
}

int age = currentYear - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}.");
