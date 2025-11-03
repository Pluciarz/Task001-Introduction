using IntroLesson.Library.Tasks;

using Xunit;

namespace IntroLesson.Tests;

public class BasicsTests
{
    [Fact]
    [Trait("TestId", "task01")]
    public void Hello_ReturnsGreeting()
    {
        var s = Task01_Hello.Greet("Jan");
        Assert.Equal("Hello, Jan!", s);
    }

    [Theory]
    [Trait("TestId", "task02")]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(25, 77)]
    public void CelsiusToFahrenheit_Works(double c, double expectedF)
    {
        var f = Task02_Temperature.CelsiusToFahrenheit(c);
        Assert.Equal(expectedF, Math.Round(f, 3));
    }

    [Fact]
    [Trait("TestId", "task03")]
    public void Sum1ToN_For_Works()
    {
        Assert.Equal(55, Task03_SumAndAverage.Sum1ToN_For(10));
    }

    [Fact]
    [Trait("TestId", "task03")]
    public void Average_Works()
    {
        var avg = Task03_SumAndAverage.Average(new[] { 2, 4, 6, 8 });
        Assert.Equal(5.0, avg, 3);
    }

    [Theory]
    [Trait("TestId", "task04")]
    [InlineData("Ala ma kota", 5)]
    [InlineData("Zażółć gęślą jaźń, a potem zatańcz na łące", 13)]
    public void CountVowels_Works(string text, int expected)
    {
        Assert.Equal(expected, Task04_Strings.CountVowels(text));
    }

    [Theory]
    [Trait("TestId", "task05")]
    [InlineData(3, "Fizz")]
    [InlineData(5, "Buzz")]
    [InlineData(15, "FizzBuzz")]
    [InlineData(7, "7")]
    public void FizzBuzz_Works(int n, string expected)
    {
        Assert.Equal(expected, Task05_FizzBuzz.FizzBuzz(n));
    }

    [Fact]
    [Trait("TestId", "task06")]
    public void OnlyEvens_Filters()
    {
        var evens = Task06_Collections.OnlyEvens(new[] { 1, 2, 3, 4, 5, 6 });
        Assert.Equal(new List<int> { 2, 4, 6 }, evens);
    }

    [Fact]
    [Trait("TestId", "task07")]
    public void Adults_Filters()
    {
        var list = new List<Student> { new("Ala", 17), new("Ola", 18), new("Jan", 21) };
        var adults = Task07_Students.Adults(list);
        Assert.Collection(adults,
            x => Assert.Equal("Ola", x.Name),
            x => Assert.Equal("Jan", x.Name)
        );
    }

    [Fact]
    [Trait("TestId", "task08")]
    public void Numbered_ProducesCorrectFormat()
    {
        var arr = Task08_Numbering.Numbered(new[] { "Ala", "Ola", "Jan" });
        Assert.Equal(new[] { "1) Ala", "2) Ola", "3) Jan" }, arr);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(5, 120)]
    [Trait("TestId", "task09")]
    public void Factorial_Works(int n, int expected)
    {
        Assert.Equal(expected, Task09_Recursion.Factorial(n));
    }

    [Theory]
    [InlineData("2", "3", 5)]
    [InlineData("10", "20", 30)]
    [InlineData("123", "456", 579)]
    [Trait("TestId", "task10")]
    public void SumStrings_Works(string a, string b, int expected)
    {
        Assert.Equal(expected, Task10_Parsing.SumStrings(a, b));
    }

}
