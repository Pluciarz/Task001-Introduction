namespace IntroLesson.Library.Tasks;
public static class Task03_SumAndAverage
{
    /// <summary>
    /// Zwraca sumę liczb od 1 do n (włącznie) używając pętli for.
    /// TODO: Użyj pętli for.
    /// </summary>
    public static int Sum1ToN_For(int n)
    {
        int suma = 0;
        for (int i = 1; i <= n; i++)
        {
            suma += i;
        }
        return suma;
    }

    /// <summary>
    /// Zwraca średnią arytmetyczną tablicy wartości.
    /// TODO: Użyj foreach do zsumowania elementów.
    /// </summary>
    public static double Average(int[] values)
    {
        int suma = 0;
        foreach(int value in values)
        {
            suma += value;
        }
        return suma / values.Length;
    }
}
