namespace IntroLesson.Library.Tasks;
public static class Task06_Collections
{
    /// <summary>
    /// Zwraca nową listę zawierającą tylko liczby parzyste z wejściowej kolekcji.
    /// TODO: Użyj foreach i operatora %.
    /// </summary>
    public static List<int> OnlyEvens(IEnumerable<int> numbers)
    {
        List<int> parzyste = new List<int>();
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                parzyste.Add(number);
            }
        }
        return parzyste;
    }
}
