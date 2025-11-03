[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/GJO2A8LB)
# IntroLesson — pierwsza lekcja C# (ok. 1h)

Zestaw 10 krótkich zadań wprowadzających podstawy C#: zmienne, arytmetyka, `for`/`foreach`, warunki,
kolekcje, rekordy, numerowanie, rekursja i parsowanie liczb.
Pracujesz w jednym rozwiązaniu: implementujesz `TODO` i uruchamiasz konsolę lub testy.

---

## Wymagania
- **.NET SDK 8.0** (lub nowszy zgodny z projektem)
- **Visual Studio 2022**

---

## Struktura rozwiązania
```
IntroLesson.sln
src/
  IntroLesson.Library/        ← TU piszesz kod (pliki w folderze Tasks)
    Tasks/
      Task01_Hello.cs
      ...
      Task10_Parsing.cs
  IntroLesson.Runner/         ← Aplikacja konsolowa uruchamiająca zadania
    Program.cs
  IntroLesson.Tests/          ← Testy jednostkowe (xUnit)
    BasicsTests.cs
README.md
```

---

## Jak uruchomić projekt (konsola)
**Visual Studio**
1. Otwórz `IntroLesson.sln`.
2. Ustaw projekt startowy na **IntroLesson.Runner**.
3. Wybierz **Build → Rebuild Solution**.
4. Uruchom (F5 lub Ctrl+F5).

**CLI**
```bash
dotnet build
dotnet run --project src/IntroLesson.Runner
```

Konsola pokaże wynik każdego zadania.
Jeśli metoda niezaimplementowana, zobaczysz komunikat `❌ TODO`.

---

## Jak uruchomić testy (xUnit)
**Visual Studio**
1. Otwórz **Test Explorer**.
2. Kliknij **Run All Tests**.

**CLI**
```bash
dotnet test
```

Testy przechodzą, gdy poprawnie zaimplementujesz metody w `IntroLesson.Library`.

---

## Gdzie pisać kod
- **Wyłącznie** w plikach:
  ```
  src/IntroLesson.Library/Tasks/*.cs
  ```
- Każda metoda zawiera komentarz **`TODO`** oraz tymczasowo rzuca `NotImplementedException`.
  Zamień to na działającą implementację.

---

## Co wolno / czego nie wolno zmieniać
✅ **Możesz:**
- Edytować **tylko** metody w `IntroLesson.Library/Tasks/*.cs`.
- Dodawać pomocnicze zmienne/metody wewnątrz tych samych klas.
- Formatować kod (styl, wcięcia, nazwy zmiennych).

❌ **Nie zmieniaj:**
- Sygnatur **publicznych** metod (nazwy, parametry, typy zwracane).
- Nazw **plików** i przestrzeni nazw.
- Projektów **Runner** i **Tests**.
- Plików `.csproj` i układu folderów.

> Zmiana sygnatur lub struktury może spowodować błędy kompilacji/testów albo błędne wyniki.

---

## Wskazówki

- Używaj `for`/`foreach`, `if/else`, operatora `%` i prostych kolekcji (`List<T>` lub `T[]` ).
- Pamiętaj o **typach** (`int`, `double`, `string`) i o **konwersji** na `string` przez `ToString()`.
- Staraj się pisać **małe metody** robiące jedną rzecz.

---

## Oczekiwane wyniki
Poniżej poprawne wyniki uruchomienia konsoli (Runner):
```
=== Task01 – Hello ===
→ Hello, Jan!

=== Task02 – C→F ===
→ 77,0

=== Task03a – Sum1ToN_For ===
→ 55

=== Task03b – Average ===
→ 5,00

=== Task04 – CountVowels ===
→ 5

=== Task05 – FizzBuzz ===
→ 1, 2, Fizz, 4, Buzz, Fizz, 7, 8, Fizz, Buzz, 11, Fizz, 13, 14, FizzBuzz

=== Task06 – OnlyEvens ===
→ 2 4 6

=== Task07 – Students Adults ===
→ Ola(18), Jan(21)

=== Task08 – Numbered ===
→ 1) Ala | 2) Ola | 3) Jan

=== Task09 – Factorial (Recursion) ===
→ 120

=== Task10 – Parsing strings ===
→ 579
```
---

## Sugerowany workflow
1. Uruchom **Runner** – zobaczysz, które zadania są jeszcze `❌ TODO`.
2. Otwórz odpowiedni plik w `Tasks/` i zaimplementuj metodę.
3. Uruchom **Runner** ponownie – sprawdź wynik.
4. Co kilka zadań odpal **testy** (`dotnet test` lub Test Explorer).
5. Powtarzaj, aż konsola i testy będą zielone.

---

## Oddawanie pracy
- Commituj małymi krokami: `Task03 – implement Average`, itp.

---

## Kryteria oceny
- Każde zadanie za 1 punkt.
- Punkt za zadanie nie jest przyznawany, jeżeli nie przestrzegano zasad (np. zmieniono sygnaturę, skorzystano z LINQ).

---

## Typowe problemy i wskazówki
- **NotImplementedException** → metoda niezaimplementowana (sprawdź `TODO`).
- **Błąd kompilacji w Runner/Tests** → nie zmieniaj sygnatur ani namespace’ów.
- **Polskie znaki w konsoli** → Runner ustawia `Console.OutputEncoding = UTF8`.
- **Parsowanie liczb** → w `Task10_Parsing` zakładamy poprawne dane (`int.Parse`).

---

## FAQ
**Czy mogę użyć LINQ?**

Nie — celem jest nauka podstawowych konstrukcji języka. Jeżeli znasz LINQ, spróbuj bez niego.

**Czy mogę dodać nowe pliki klas?**

Nie — trzymaj się istniejących plików w `Tasks/`. Dzięki temu testy i Runner pozostają spójne.

---

Powodzenia! Uruchamiaj często, rób małe kroki i pilnuj sygnatur metod. 🚀
