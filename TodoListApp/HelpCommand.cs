public class HelpCommand : ICommand
{
    public void Execute() => Console.WriteLine("""
help — справка, profile — профиль, exit — выход
add "текст" — добавить задачу
add -m или --multiline — ввод до отдельной строки !end
view — список задач. Флаги можно объединять, например view -is
-i --index — индекс, -s --status — статус, -d --update-date — дата
-a --all — все столбцы
read 0 — полный текст, done 0 — отметить выполнение
update 0 "текст" — изменить, delete 0 — удалить
""");
}
