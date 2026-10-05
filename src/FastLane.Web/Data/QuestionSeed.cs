using FastLane.Web.Models;

namespace FastLane.Web.Data;

// Startspørsmål for MVP-en, ett per karriere. Id-ene er faste fordi HasData krever det.
public static class QuestionSeed
{
    public static readonly Question[] Questions =
    [
        new()
        {
            Id = 1, Career = Career.Frontend, Rank = Rank.Junior,
            Text = "Hvilket HTML-element brukes for den største overskriften?",
            Options = ["<h6>", "<head>", "<h1>", "<header>"],
            CorrectIndex = 2,
            Explanation = "<h1> er hovedoverskriften. <head> inneholder metadata, og <header> er en del av siden."
        },
        new()
        {
            Id = 2, Career = Career.Backend, Rank = Rank.Junior,
            Text = "Hva returnerer metoden for Sum(3)?",
            CodeSnippet = "int Sum(int n)\n{\n    int total = 0;\n    for (int i = 1; i <= n; i++) total += i;\n    return total;\n}",
            Options = ["3", "5", "6", "0"],
            CorrectIndex = 2,
            Explanation = "Løkken legger sammen 1 + 2 + 3, som blir 6."
        },
        new()
        {
            Id = 3, Career = Career.Database, Rank = Rank.Junior,
            Text = "Hvilket SQL-nøkkelord brukes for å hente data fra en tabell?",
            Options = ["GET", "SELECT", "READ", "FETCH"],
            CorrectIndex = 1,
            Explanation = "SELECT henter rader, for eksempel SELECT * FROM Players."
        },
    ];
}
