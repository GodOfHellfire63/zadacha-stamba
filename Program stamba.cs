
using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    
    static List<string> filmTitles = new List<string>();
    static List<int> filmDurations = new List<int>();   
    static List<string> filmGenres = new List<string>();

    
    static List<string> screeningCodes = new List<string>();      
    static List<string> screeningFilmTitles = new List<string>(); 
    static List<string> screeningTimes = new List<string>();      

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;

        LoadSampleData();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Кино система ===");
            Console.WriteLine("1. Покажи всички филми");
            Console.WriteLine("2. Добави филм");
            Console.WriteLine("3. Изтрий филм");
            Console.WriteLine("4. Търси филми по жанр");
            Console.WriteLine("5. Покажи всички прожекции");
            Console.WriteLine("6. Добави прожекция");
            Console.WriteLine("7. Изтрий прожекция");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowFilms(); break;
                case "2": AddFilm(); break;
                case "3": DeleteFilm(); break;
                case "4": SearchFilmsByGenre(); break;
                case "5": ShowScreenings(); break;
                case "6": AddScreening(); break;
                case "7": DeleteScreening(); break;
                case "0": return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    static void LoadSampleData()
    {
        LoadSampleFilms();
        LoadSampleScreenings();
    }

 

    static void LoadSampleFilms()
    {
        filmTitles.Add("Интерстелар"); filmDurations.Add(169); filmGenres.Add("Фантастика");
        filmTitles.Add("Кръстникът"); filmDurations.Add(175); filmGenres.Add("Драма");
        filmTitles.Add("Дарън"); filmDurations.Add(98); filmGenres.Add("Комедия");
        filmTitles.Add("Матрицата"); filmDurations.Add(136); filmGenres.Add("Фантастика");
        filmTitles.Add("Шрек"); filmDurations.Add(90); filmGenres.Add("Анимация");
    }

   
    static bool FilmExists(string title)
    {
        foreach (string t in filmTitles)
        {
            if (string.Equals(t, title, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    static void ShowFilms()
    {
        if (filmTitles.Count == 0)
        {
            Console.WriteLine("Няма филми.");
            return;
        }

        for (int i = 0; i < filmTitles.Count; i++)
            Console.WriteLine($"{i + 1}. {filmTitles[i]}, {filmDurations[i]} мин., жанр: {filmGenres[i]}");
    }

    static void AddFilm()
    {
        Console.Write("Заглавие: ");
        string title = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Заглавието не може да е празно.");
            return;
        }
        title = title.Trim();

        if (FilmExists(title))
        {
            Console.WriteLine("Филм с това заглавие вече съществува.");
            return;
        }

        Console.Write("Продължителност (минути): ");
        if (!int.TryParse(Console.ReadLine(), out int duration) || duration <= 0)
        {
            Console.WriteLine("Невалидна продължителност.");
            return;
        }

        Console.Write("Жанр: ");
        string genre = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(genre))
        {
            Console.WriteLine("Жанрът не може да е празен.");
            return;
        }

        filmTitles.Add(title);
        filmDurations.Add(duration);
        filmGenres.Add(genre.Trim());
        Console.WriteLine("Филмът е добавен.");
    }

    static void DeleteFilm()
    {
        if (filmTitles.Count == 0)
        {
            Console.WriteLine("Няма филми за изтриване.");
            return;
        }

        ShowFilms();
        Console.Write("Номер за изтриване: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > filmTitles.Count)
        {
            Console.WriteLine("Няма такъв номер.");
            return;
        }

        string title = filmTitles[n - 1];
        filmTitles.RemoveAt(n - 1);
        filmDurations.RemoveAt(n - 1);
        filmGenres.RemoveAt(n - 1);

        
        int removedScreenings = 0;
        for (int i = screeningFilmTitles.Count - 1; i >= 0; i--)
        {
            if (string.Equals(screeningFilmTitles[i], title, StringComparison.OrdinalIgnoreCase))
            {
                screeningCodes.RemoveAt(i);
                screeningFilmTitles.RemoveAt(i);
                screeningTimes.RemoveAt(i);
                removedScreenings++;
            }
        }

        Console.WriteLine($"Филмът е изтрит. Изтрити прожекции: {removedScreenings}.");
    }

    static void SearchFilmsByGenre()
    {
        if (filmTitles.Count == 0)
        {
            Console.WriteLine("Няма филми.");
            return;
        }

        Console.Write("Жанр за търсене: ");
        string genre = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(genre))
        {
            Console.WriteLine("Не е въведен жанр.");
            return;
        }

        bool found = false;
        for (int i = 0; i < filmTitles.Count; i++)
        {
            if (filmGenres[i].IndexOf(genre.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Console.WriteLine($"{i + 1}. {filmTitles[i]}, {filmDurations[i]} мин., жанр: {filmGenres[i]}");
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("Няма филми от този жанр.");
    }

   

    static void LoadSampleScreenings()
    {
        // TODO (другарчето)
    }

    static void ShowScreenings()
    {
        // TODO (другарчето)
        Console.WriteLine("Още не е реализирано.");
    }

    static void AddScreening()
    {
        // TODO (другарчето)
        Console.WriteLine("Още не е реализирано.");
    }

    static void DeleteScreening()
    {
        // TODO (другарчето)
        Console.WriteLine("Още не е реализирано.");
    }
}
