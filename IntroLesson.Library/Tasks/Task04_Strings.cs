namespace IntroLesson.Library.Tasks;
public static class Task04_Strings
{
    /// <summary>
    /// Zwraca liczbę samogłosek (a, e, i, o, u, y, ą, ę, ó) w napisie (bez względu na wielkość liter).
    /// TODO: Użyj foreach i prostego warunku if.
    /// </summary>
    public static int CountVowels(string text)
    {
        int suma = 0;
        string samogloski = "aeiouyąęó";
        foreach(char character in text)
        {
            if (samogloski.Contains(char.ToLower(character)))
            {
                suma++;
            }
        }
        return suma;
    }
}
