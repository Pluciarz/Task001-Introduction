namespace IntroLesson.Library.Tasks;

public record Student(string Name, int Age);

public static class Task07_Students
{
    /// <summary>
    /// Zwraca listę tylko pełnoletnich studentów (Age >= 18).
    /// TODO: Użyj foreach i if; dodawaj do nowej listy.
    /// </summary>
    public static List<Student> Adults(IEnumerable<Student> students)
    {
        List<Student> Pelnoletni = new List<Student>();
        foreach (Student s in students)
        {
            if (s.Age >= 18)
            {
                Pelnoletni.Add(s);
            }
        }
        return Pelnoletni;
    }
}
