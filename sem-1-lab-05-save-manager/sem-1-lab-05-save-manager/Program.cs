using Newtonsoft.Json;
namespace sem_1_lab_05_save_manager;

public class SaveData
{
    public string Character { get; set; }
    public string Map { get; set; }
    public Position Position { get; set; }
    public int Health { get; set; }
    public List<string> Inventory { get; set; }
}

public class SaveEntry
{
    public string Name { get; set;}
    public string File { get; set;}
    public string UpdatedAt { get; set;}
}

public class Position
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class Program
{
    public static List<SaveEntry> LoadIndex(string indexPath)
    {

        if (File.Exists(indexPath))
        {
            try
            {
                string json = File.ReadAllText(indexPath);

                List<SaveEntry> index = JsonConvert.DeserializeObject<List<SaveEntry>>(json);

                if (index != null)
                {
                    return index;
                }

                else
                {
                    Console.WriteLine("Индекс пуст или содержит некорректные данные");
                    return null;
                }
            }

            catch
            {
                Console.WriteLine("Ошибка при чтении или обработке JSON");

                return null;
            }
        }

        else
        {
            Console.WriteLine("Файл не найден");

            return null;
        }

    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        string united = Path.Combine(savesDirectory, entry.File);
        if (File.Exists(united))
        {
            try
            {
                string saves = File.ReadAllText(united);
                SaveData save = JsonConvert.DeserializeObject<SaveData>(saves);

                if (save != null)
                {
                    return save;
                }

                else
                {
                    Console.WriteLine("Сохранение пустое или содержит некорректные данные");
                    return null;
                }
                
            }

            catch
            {
                Console.WriteLine("Ошибка при чтении или обработке JSON");

                return null;
            }
        }

        else
        {
            Console.WriteLine("Файл не найден");

            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine($"Сохранение: {entry.Name}");
        Console.WriteLine($"Имя персонажа: {save.Character}");
        Console.WriteLine($"Карта: {save.Map}");
        Console.WriteLine($"Здоровье: {save.Health}");
        Console.WriteLine($"Координаты: {save.Position.X}, {save.Position.Y}");
        Console.WriteLine($"Интвентарь: {string.Join(", ", save.Inventory)}");
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        foreach (SaveEntry entry in entries)
        {
            if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }

        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        string path = Path.Combine(savesDirectory, entry.File);

        string json = JsonConvert.SerializeObject(save, Formatting.Indented);
        
        File.WriteAllText(path, json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        string json = JsonConvert.SerializeObject(entries, Formatting.Indented);

        File.WriteAllText(indexPath, json);
    }

    public static bool CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string sourcePath = Path.Combine(savesDirectory, entry.File);
        string destinationPath = Path.Combine(backupsDirectory, entry.File);

        if (File.Exists(sourcePath))
        {
            File.Copy(sourcePath, destinationPath, overwrite: true);
            return true;
        }
        else
        {
            Console.WriteLine("Файл не существует");
            return false;
        }
    }

    public static bool RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string sourcePath = Path.Combine(savesDirectory, entry.File);
        string destinationPath = Path.Combine(backupsDirectory, entry.File);

        if (File.Exists(destinationPath))
        {
            File.Copy(destinationPath, sourcePath, overwrite: true);
            return true;
        }
        else
        {
            Console.WriteLine("Резервная копия не найдена");
            return false;
        }
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string sourcePath = Path.Combine(savesDirectory, entry.File);

        if (File.Exists(sourcePath))
        {
            File.Delete(sourcePath);
        }

        else
        {
            Console.WriteLine("Файл не существует");
        }

        entries.Remove(entry);

        SaveIndex(indexPath, entries);
    }

    public static void Main(string[] args)
    {
        string index = "index.json";

        List<SaveEntry> entries = LoadIndex(index);

        if (entries == null)
        {
            return;
        }

        string savesDirectory = "saves";
        string backupsDirectory = "backups";

        Directory.CreateDirectory(savesDirectory);
        Directory.CreateDirectory(backupsDirectory);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Показать список сохранений");
            Console.WriteLine("2. Посмотреть данные сохранения");
            Console.WriteLine("3. Изменить данные сохранения");
            Console.WriteLine("4. Создать резервную копию");
            Console.WriteLine("5. Восстановить резервную копию");
            Console.WriteLine("6. Удалить сохранение");
            Console.WriteLine("7. Выход");
            Console.WriteLine();

            Console.Write("Выберите пункт меню: ");
            string choise = Console.ReadLine();
            Console.WriteLine();

            if (choise == "1")
            {
                foreach (SaveEntry entry in entries)
                {
                    Console.WriteLine(entry.Name);
                    Console.WriteLine(entry.File);
                    Console.WriteLine(entry.UpdatedAt);
                }
            }

            else if (choise == "2")
            {
                Console.Write("Введите название сохранения: ");
                string name = Console.ReadLine();

                SaveEntry entry = FindByName(entries, name);

                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено");
                    continue;
                }

                SaveData save = LoadSave(savesDirectory, entry);

                if (save == null)
                {
                    Console.WriteLine("Не удалось загрузить сохранение");
                    continue;
                }
                
                PrintSave(entry, save);
            }

            else if (choise == "3")
            {
                Console.Write("Введите название сохранения: ");
                string name = Console.ReadLine();

                SaveEntry entry = FindByName(entries, name);

                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено");
                    continue;
                }

                SaveData save = LoadSave(savesDirectory, entry);

                if (save == null)
                {
                    Console.WriteLine("Не удалось загрузить сохранение");
                    continue;
                }

                //Console.WriteLine("Что хотите изменить?");
                //Console.WriteLine("1. Карту");
                //Console.WriteLine("2. Координаты");
                //Console.WriteLine("3. Здоровье");
                //Console.WriteLine("4. Инвентарь");

                //Console.Write("Выбор: ");
                //string change = Console.ReadLine();

                Console.Write($"Новая карта (сейчас: {save.Map}): ");
                string newMap = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newMap))
                {
                    save.Map = newMap;
                }

                Console.Write($"Новая координата X (сейчас: {save.Position.X}): ");
                string newX = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newX))
                {
                    if (int.TryParse(newX, out int x))
                    {
                        save.Position.X = x;
                    }
                    else
                    {
                        Console.WriteLine("Некорректная координата X");
                    }
                }

                Console.Write($"Новая координата Y (сейчас: {save.Position.Y}): ");
                string newY = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newY))
                {
                    if (int.TryParse(newY, out int y))
                    {
                        save.Position.Y = y;
                    }
                    else
                    {
                        Console.WriteLine("Некорректная координата Y");
                    }
                }

                Console.Write($"Новое здоровье (сейчас: {save.Health}): ");
                string newHealth = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newHealth))
                {
                    if (int.TryParse(newHealth, out int health))
                    {
                        save.Health = health;
                    }
                    else
                    {
                        Console.WriteLine("Некорректное значение. Здоровье не изменено.");
                    }
                }

                Console.Write($"Новый инвентарь (сейчас: {string.Join(", ", save.Inventory)}): ");
                string newInventory = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newInventory))
                {
                    save.Inventory = newInventory
                        .Split(',')
                        .Select(item => item.Trim())
                        .ToList();
                }

                SaveGame(savesDirectory, entry, save);

                entry.UpdatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

                SaveIndex(index, entries);


            }

            else if (choise == "4")
            {
                Console.Write("Введите название сохранения: ");
                string name = Console.ReadLine();

                SaveEntry entry = FindByName(entries, name);

                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено");
                    continue;
                }

                bool created = CreateBackup(savesDirectory, backupsDirectory, entry);

                if (created)
                {
                    Console.WriteLine("Резервная копия создана");
                }
            }

            else if (choise == "5")
            {
                Console.Write("Введите название сохранения: ");
                string name = Console.ReadLine();

                SaveEntry entry = FindByName(entries, name);

                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено");
                    continue;
                }

                bool restored = RestoreBackup(savesDirectory, backupsDirectory, entry);

                if (restored)
                {
                    Console.WriteLine("Резервная копия восстановлена");
                }
            }

            else if (choise == "6")
            {
                Console.Write("Введите название сохранения: ");
                string name = Console.ReadLine();

                SaveEntry entry = FindByName(entries, name);

                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено");
                    continue;
                }

                DeleteSave(savesDirectory, index, entries, entry);

                Console.WriteLine("Сохранение удалено");
            }

            else if (choise == "7")
            {
                Console.WriteLine("Выход");
                break;
            }

            else
            {
                Console.WriteLine("Неверный пункт меню");
            }
        } 
    }
}