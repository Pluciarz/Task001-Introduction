using IntroLesson.Library.Tasks;

static void Run(string title, Func<string> action)
{
    Console.WriteLine($"\n=== {title} ===");
    try
    {
        var result = action();
        Console.WriteLine($"→ {result}");
    }
    catch (NotImplementedException)
    {
        Console.WriteLine("❌ TODO: Metoda niezaimplementowana (NotImplementedException).");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Błąd: {ex.GetType().Name} - {ex.Message}");
    }
}

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("IntroLesson – Pierwsza lekcja C# (3h)\n");
Console.WriteLine("Wskazówki:");
Console.WriteLine(" - Zajrzyj do plików w IntroLesson.Library/Tasks i zaimplementuj metody oznaczone TODO.");
Console.WriteLine(" - Uruchamiaj ponownie, aby sprawdzić postęp. Każdy rozdział to oddzielne zadanie.");
Console.WriteLine(" - Zadania są poukładane od bardziej trywialnych do trywialnych.\n");

Run("Task01 – Hello", () => Task01_Hello.Greet("Jan"));
Run("Task02 – C→F", () => Task02_Temperature.CelsiusToFahrenheit(25).ToString("0.0"));
Run("Task03a – Sum1ToN_For", () => Task03_SumAndAverage.Sum1ToN_For(10).ToString());
Run("Task03b – Average", () => Task03_SumAndAverage.Average(new[] { 2, 4, 6, 8 }).ToString("0.00"));
Run("Task04 – CountVowels", () => Task04_Strings.CountVowels("Zażółć gęślą jaźń").ToString());
Run("Task05 – FizzBuzz", () => string.Join(", ", Enumerable.Range(1, 15).Select(Task05_FizzBuzz.FizzBuzz)));
Run("Task06 – OnlyEvens", () => string.Join(" ", Task06_Collections.OnlyEvens(new[] {1,2,3,4,5,6})));
Run("Task07 – Students Adults", () => {
    var list = new List<Student> { new("Ala",17), new("Ola",18), new("Jan",21) };
    var adults = Task07_Students.Adults(list);
    return string.Join(", ", adults.Select(s => $"{s.Name}({s.Age})"));
});
Run("Task08 – Numbered", () => string.Join(" | ", Task08_Numbering.Numbered(new[] {"Ala","Ola","Jan"})));
Run("Task09 – Factorial (Recursion)", () => Task09_Recursion.Factorial(5).ToString());
Run("Task10 – Parsing strings", () => Task10_Parsing.SumStrings("123", "456").ToString());

Console.WriteLine("\nKoniec. Jeśli gdzieś widzisz '❌ TODO', otwórz wskazane zadanie i je zaimplementuj.");
