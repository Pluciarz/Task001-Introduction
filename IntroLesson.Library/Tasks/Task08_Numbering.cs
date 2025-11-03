namespace IntroLesson.Library.Tasks;
public static class Task08_Numbering
{
    /// <summary>
    /// Numeruje elementy kolekcji w formacie: "1) Ala", "2) Ola", ...
    /// TODO: Użyj pętli for lub foreach z licznikiem.
    /// </summary>
    public static string[] Numbered(IEnumerable<string> items)
    {
        int licznik = 0;
        List<string> items1 = new List<string>();
        foreach (string item in items)
        {
            licznik++;
            items1.Add($"{licznik}) {item}");
        }
        return items1.ToArray();
    }
}
