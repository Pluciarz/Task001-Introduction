namespace IntroLesson.Library.Tasks;
public static class Task05_FizzBuzz
{
    /// <summary>
    /// Klasyczne FizzBuzz:
    /// - jeżeli n podzielne przez 3 i 5 -> "FizzBuzz"
    /// - jeżeli tylko przez 3 -> "Fizz"
    /// - jeżeli tylko przez 5 -> "Buzz"
    /// - w przeciwnym razie -> n jako string
    /// TODO: Użyj operatorów % i instrukcji if/else.
    /// </summary>
    public static string FizzBuzz(int n)
    {
        if (n % 3 == 0 && n % 5 == 0)
        {
            return "FizzBuzz";
        }
        else if (n % 3 == 0)
        {
            return "Fizz";
        }
        else if (n % 5 == 0)
        {
            return "Buzz";
        }
        else
        {
            return n.ToString();
        }
    }
}
