using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr17_Giniyatullina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Переменная, чтобы запомнить какое задание выбрал пользователь
        private int currentTask = 0;
        public MainWindow()
        {
            InitializeComponent();
            ResultBox.Text = "Выберите задание из меню. Затем введите данные и нажмите 'Выполнить'";
            ExtraInputBox.Visibility = Visibility.Collapsed;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            currentTask = 1;

            // Заполняем поле ввода готовым текстом из задания
            InputBox.Text = "Слон и моська. Слон повстречал моську и СЛОН...";

            // Показываем дополнительное поле для ввода слова
            ExtraInputBox.Visibility = Visibility.Visible;
            ExtraInputBox.Text = "слон";
            // Меняем подпись для дополнительного поля
            ExtraInputLabel.Text = "Введите слово для поиска:";

            RunButton.Content = "Найти слово";

            // Подсказка для пользователя
            ResultBox.Text = "Задание 1: Введите слово для поиска в поле 'Дополнительный ввод'.\n" +
                            "Программа посчитает, сколько раз оно встречается в тексте.\n" +
                            "Регистр не важен (слон, Слон, СЛОН - считается одинаково).";
        }
        private void ExecuteTask1()
        {
            // Просим пользователя ввести слово через отдельное окошко
            string searchWord = ExtraInputBox.Text.Trim();

            // Проверяем, ввел ли пользователь что-то
            if (string.IsNullOrWhiteSpace(searchWord))
            {
                ResultBox.Text = "Вы не ввели слово для поиска!";
                return;
            }

            // Получаем текст из текстового поля
            string text = InputBox.Text;

            // Разбиваем текст на отдельные слова
            // Убираем знаки препинания - заменяем их на пробелы
            string cleanText = text;
            // Убираем точки, запятые, восклицательные знаки и т.д.
            cleanText = cleanText.Replace('.', ' ');
            cleanText = cleanText.Replace(',', ' ');
            cleanText = cleanText.Replace('!', ' ');
            cleanText = cleanText.Replace('?', ' ');
            cleanText = cleanText.Replace(';', ' ');
            cleanText = cleanText.Replace(':', ' ');

            // Разделяем текст на массив слов (по пробелам)
            string[] words = cleanText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            //считаем количество слов, которые совпадают с искомым (без учета регистра)
            int count = words.Count(w => string.Equals(w, searchWord, StringComparison.OrdinalIgnoreCase));

            // Выводим результат
            ResultBox.Text = $"Исходный текст: \"{text}\"\n\n" +
                            $"Ищем слово: \"{searchWord}\"\n" +
                            $"Найдено вхождений: {count}\n\n" +
                            $"Пояснение: найдено {count} раз(а), потому что мы не учитываем регистр букв.";
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            currentTask = 2;

            ExtraInputBox.Visibility = Visibility.Collapsed;

            // Пример данных для задания
            InputBox.Text = "abc123/def456\nxyz/789\nHello/World\nTest/Data\nnoSlashHere\n12/34/56";

            RunButton.Content = "Выполнить задание 2";

            ResultBox.Text = "Задание 2:\n" +
                            "А) Подсчет цифр в массиве\n" +
                            "Б) Вывод элементов до символа /\n" +
                            "В) Вывод элементов после / с изменением регистра и сохранение в файл";

        }
        private void ExecuteTask2()
        {
            // Разбиваем текст на строки (каждая строка - элемент массива)
            string[] lines = InputBox.Text.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            StringBuilder result = new StringBuilder();

            // A) подсчет цифр
            int totalDigits = 0;
            List<char> allDigits = new List<char>();

            // Проходим по каждой строке
            foreach (string line in lines)
            {
                // Проверяем каждый символ
                foreach (char ch in line)
                {
                    if (char.IsDigit(ch))
                    {
                        totalDigits++;
                        allDigits.Add(ch);
                    }
                }
            }

            result.AppendLine("=== ЗАДАНИЕ 2А ===");
            result.AppendLine($"Количество цифр в массиве: {totalDigits}");
            result.AppendLine($"Все найденные цифры: {string.Join(", ", allDigits)}");
            result.AppendLine();

            // Б) вывод до первого
            result.AppendLine("=== ЗАДАНИЕ 2Б ===");
            result.AppendLine("Элементы до первого символа '/':");

            foreach (string line in lines)
            {
                // Ищем позицию символа /
                int slashPos = line.IndexOf('/');

                if (slashPos >= 0) // Если нашли /
                {
                    // Берем часть строки до /
                    string beforeSlash = line.Substring(0, slashPos);
                    result.AppendLine($"  {beforeSlash}");
                }
                else // Если / нет, выводим всю строку
                {
                    result.AppendLine($"  {line}");
                }
            }
            result.AppendLine();

            // В) после / с изменением регистра и запись в файл
            result.AppendLine("=== ЗАДАНИЕ 2В ===");
            result.AppendLine("Элементы после последнего символа '/' (с измененным регистром):");

            List<string> afterSlashList = new List<string>();

            foreach (string line in lines)
            {
                // Ищем последний символ /
                int lastSlashPos = line.LastIndexOf('/');

                if (lastSlashPos >= 0 && lastSlashPos < line.Length - 1)
                {
                    // Берем часть после /
                    string afterSlash = line.Substring(lastSlashPos + 1);

                    // Меняем регистр: большие буквы -> маленькие, маленькие -> большие
                    string changedCase = "";
                    foreach (char ch in afterSlash)
                    {
                        if (char.IsUpper(ch))
                            changedCase += char.ToLower(ch);
                        else if (char.IsLower(ch))
                            changedCase += char.ToUpper(ch);
                        else
                            changedCase += ch; // цифры и другие символы не меняем
                    }

                    afterSlashList.Add(changedCase);
                    result.AppendLine($"  {changedCase}");
                }
            }

            // Сохраняем в файл
            string fileName = "ResultTask2.txt";
            File.WriteAllLines(fileName, afterSlashList);
            result.AppendLine($"\nНовый массив сохранен в файл: {fileName}");

            ResultBox.Text = result.ToString();
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            currentTask = 3;

            ExtraInputBox.Visibility = Visibility.Collapsed;

            // Пример данных (разделители: ; и пробелы)
            InputBox.Text = "5,1 ; 1,3 ; 9,2 ; 2 ; 3 ; 5,1 ; 3";

            RunButton.Content = "Выполнить задание 3";

            ResultBox.Text = "Задание 3:\n" +
                            "А) Для каждого числа показать, сколько раз оно встречается\n" +
                            "Б) Создать новый массив, где каждый элемент умножен на его частоту";
        }
        private void ExecuteTask3()
        {
            // Получаем текст и разбиваем его на части
            string text = InputBox.Text;

            // Заменяем точку на запятую (для русской локали)
            text = text.Replace('.', ',');

            // Разделяем по пробелам, точкам с запятой, запятым
            string[] parts = text.Split(new char[] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);

            // Преобразуем строки в числа (double)
            List<double> numbers = new List<double>();
            foreach (string part in parts)
            {
                double num;
                if (double.TryParse(part, out num))
                {
                    numbers.Add(num);
                }
            }

            if (numbers.Count == 0)
            {
                ResultBox.Text = "Не удалось распознать числа! Введите числа через пробел или ;";
                return;
            }

            StringBuilder result = new StringBuilder();

            // А считаем частоту каждого числа
            result.AppendLine("=== ЗАДАНИЕ 3А ===");
            result.AppendLine("Число\t\tЧастота");
            result.AppendLine("------------------------");

            // Используем LINQ GroupBy для группировки одинаковых чисел
            var groups = numbers.GroupBy(n => n);

            foreach (var group in groups)
            {
                result.AppendLine($"{group.Key}\t\t{group.Count()}");
            }

            // Б новый массив: число * частота
            result.AppendLine("\n=== ЗАДАНИЕ 3Б ===");
            result.AppendLine("Новый массив (каждое число * его частоту):");

            List<double> newArray = new List<double>();

            // Для каждого числа в исходном массиве
            foreach (double num in numbers)
            {
                // Находим частоту этого числа
                int frequency = numbers.Count(n => n == num);
                // Умножаем
                double newValue = num * frequency;
                newArray.Add(newValue);
            }

            // Выводим новый массив
            result.Append(string.Join(" ; ", newArray));

            ResultBox.Text = result.ToString();
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            currentTask = 4;

            ExtraInputBox.Visibility = Visibility.Visible;
            ExtraInputBox.Text = "104000000";

            InputBox.Text = "В этом задании данные читаются из файла Countries.txt";

            RunButton.Content = "Выполнить задание 4";

            ResultBox.Text = "Задание 4:\n" +
                            "Программа:\n" +
                            "1. Читает страны из файла Countries.txt\n" +
                            "2. Спрашивает минимальную численность населения\n" +
                            "3. Отбирает страны с населением больше указанного\n" +
                            "4. Сортирует по длине названия, затем по алфавиту";
        }
        private void ExecuteTask4()
        {
            string filePath = "Countries.txt";

            // Если файл не существует, создаем его с тестовыми данными
            if (!File.Exists(filePath))
            {
                // Создаем тестовый файл
                string[] testData = new string[]
                {
                    "Россия 146023195",
                    "Сингапур 6058739",
                    "США 335028178",
                    "Франция 65790152",
                    "Индия 1408044253",
                    "Бразилия 215681045",
                    "Египет 105838455"
                };
                File.WriteAllLines(filePath, testData);

                MessageBox.Show("Создан файл Countries.txt с тестовыми данными",
                              "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            // Спрашиваем у пользователя минимальную численность
            string input = ExtraInputBox.Text.Trim();

            long minPopulation;
            if (!long.TryParse(input, out minPopulation))
            {
                ResultBox.Text = "Ошибка: нужно ввести целое число!";
                return;
            }

            // Читаем все строки из файла
            string[] allLines = File.ReadAllLines(filePath);

            // Создаем список для хранения информации о странах
            List<Country> countries = new List<Country>();

            // Разбираем каждую строку
            foreach (string line in allLines)
            {
                // Убираем лишние пробелы
                string trimmedLine = line.Trim();
                if (string.IsNullOrWhiteSpace(trimmedLine))
                    continue;

                // Разделяем строку на части по пробелу
                string[] parts = trimmedLine.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length >= 2)
                {
                    string name = parts[0];
                    long population;

                    if (long.TryParse(parts[1], out population))
                    {
                        countries.Add(new Country() { Name = name, Population = population });
                    }
                }
            }

            // используем LINQ: фильтруем, сортируем
            var filteredCountries = countries
                .Where(c => c.Population > minPopulation) 
                .OrderBy(c => c.Name.Length)     
                .ThenBy(c => c.Name)        
                .ToList();

            // Выводим результат
            StringBuilder result = new StringBuilder();
            result.AppendLine($"Страны с населением больше {minPopulation:N0} человек:");
            result.AppendLine($"Отсортировано по длине названия, затем по имени");
            result.AppendLine(new string('-', 50));

            if (filteredCountries.Count == 0)
            {
                result.AppendLine("Нет стран, подходящих под условие!");
            }
            else
            {
                foreach (var country in filteredCountries)
                {
                    result.AppendLine($"{country.Name,-15} {country.Population:N0} чел.");
                }
            }

            ResultBox.Text = result.ToString();
        }

        // Вспомогательный класс для хранения информации о стране
        public class Country
        {
            public string Name { get; set; }
            public long Population { get; set; }
        }

        private void RunButton_Click(object sender, RoutedEventArgs e)
        {
            switch (currentTask)
            {
                case 1:
                    ExecuteTask1();
                    break;
                case 2:
                    ExecuteTask2();
                    break;
                case 3:
                    ExecuteTask3();
                    break;
                case 4:
                    ExecuteTask4();
                    break;
                default:
                    ResultBox.Text = "Сначала выберите задание из меню!";
                    break;
            }
        }
    }
}