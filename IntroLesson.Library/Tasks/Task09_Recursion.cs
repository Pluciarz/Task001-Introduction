namespace IntroLesson.Library.Tasks;
public static class Task09_Recursion
{
    /// <summary>
    /// Oblicza silnię liczby n za pomocą **rekursji**.
    /// Przypomnienie:
    /// - 0! = 1
    /// - n! = n * (n-1)!
    ///
    /// TODO: Zaimplementuj rekurencyjnie obliczanie silni.
    /// Podpowiedź: użyj warunku if (n == 0) return 1;
    /// </summary>
    public static int Factorial(int n)
    {
       if (n == 0) return 1;
       return n * Factorial(n - 1);
    }
}
