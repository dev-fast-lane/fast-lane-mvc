namespace FastLane.Web.Models;

// Content for the school screen (help a student, study, exam). Serialized to JSON for school.js.
// The exam question is not here: it comes from the database and its answer stays on the server.
public record SchoolBook(string Title, string Heading, string Text, string Code);

// Type is "fill", "output" or "tf". Fill uses Answer, output uses Options + Correct,
// tf uses CorrectBool. Explanation is shown after answering.
public record StudyQuestion(
    string Type, string Prompt, string? Code, string[]? Answer,
    string[]? Options, int Correct, bool CorrectBool, string Explanation);

public record SchoolContent(
    string Accent, string SchoolName,
    string HelpFile, string HelpAsk, string[] HelpLines, int HelpBugIndex, string HelpFix,
    string StudyTopic, string StudyText, string StudyCode, StudyQuestion[] StudyPool)
{
    // One accent color per school, from the Sweetie 16 palette
    public static SchoolContent For(Career? career) => career switch
    {
        Career.Frontend => Frontend,
        Career.Database => Database,
        _ => Backend   // Backend and Full-stack Academy
    };

    private static readonly SchoolContent Frontend = new(
        "#ef7d57", "Frontend School",
        "index.html", "Menyen min ser rar ut etter «Om oss». Ser du feilen?",
        ["<ul>", "  <li>Hjem</li>", "  <li>Om oss</li", "  <li>Kontakt</li>", "</ul>"], 2,
        "Linje 3 mangler > i </li>. Nettleseren slår da sammen de to punktene.",
        "HTML, CSS og JS",
        "<h1> er hovedoverskriften. En CSS-klasse velges med punktum. I JS bruker du const for verdier som ikke endres, og let for verdier som endres.",
        "<h1 class=\"tittel\">Fast Lane</h1>\n.tittel { color: red; }\nlet poeng = 0;",
        [
            new("fill", "Fyll inn taggen for den største overskriften.", "<____>Fast Lane</h1>", ["h1"], null, 0, false, "Start- og slutt-taggen må matche: <h1> … </h1>."),
            new("fill", "Hvilken egenskap setter tekstfargen?", ".knapp { ____: red; }", ["color"], null, 0, false, "color setter tekstfarge. background setter bakgrunn."),
            new("output", "Hva skrives ut?", "let poeng = 2;\npoeng = poeng * 3;\nconsole.log(poeng);", null, ["2", "5", "6", "23"], 2, false, "poeng blir 2 * 3 = 6."),
            new("tf", "En const-variabel kan få en ny verdi senere.", null, null, null, 0, false, "const kan ikke tilordnes på nytt. Bruk let."),
            new("tf", "#meny velger elementet med id=\"meny\".", null, null, null, 0, true, "# velger id, punktum velger klasse."),
        ]);

    private static readonly SchoolContent Backend = new(
        "#41a6f6", "Backend School",
        "Program.cs", "Sum(3) skal gi 6, men jeg får 3. Hvilken linje er feil?",
        ["int Sum(int n)", "{", "    int total = 0;", "    for (int i = 1; i < n; i++)", "        total += i;", "    return total;", "}"], 3,
        "Linje 4: i < n stopper før n. Det skal være i <= n.",
        "Løkker og metoder",
        "En for-løkke har start, betingelse og steg. En metode har returtype, navn og parametere, og return sender verdien tilbake.",
        "for (int i = 0; i < 3; i++)\n    Console.Write(i);\n\nint Dobbel(int x) { return x * 2; }",
        [
            new("output", "Hva skrives ut?", "for (int i = 0; i < 3; i++)\n    Console.Write(i);", null, ["012", "123", "0123", "3"], 0, false, "i starter på 0 og stopper før 3."),
            new("fill", "Fyll inn ordet som sender verdien tilbake.", "int Dobbel(int x)\n{\n    ____ x * 2;\n}", ["return"], null, 0, false, "return avslutter metoden og gir tilbake verdien."),
            new("fill", "Hvilken metode legger til et element i listen?", "var navn = new List<string>();\nnavn.____(\"Ada\");", ["add"], null, 0, false, "List<T>.Add legger til på slutten."),
            new("output", "Hva skrives ut?", "int x = 7 / 2;\nConsole.Write(x);", null, ["3.5", "3", "4", "7/2"], 1, false, "Heltallsdivisjon kutter desimalene: 7 / 2 = 3."),
            new("tf", "Betingelsen i < n tar med n i løkken.", null, null, null, 0, false, "i < n stopper før n. Bruk i <= n for å ta med n."),
        ]);

    private static readonly SchoolContent Database = new(
        "#38b764", "Database School",
        "query.sql", "Spørringen min gir syntaksfeil. Hvor er det galt?",
        ["SELECT Name, Points", "FROM Players", "WHERE Points > 100", "ORDER Points DESC;"], 3,
        "Linje 4: det heter ORDER BY, ikke bare ORDER.",
        "SELECT, WHERE og ORDER BY",
        "SELECT velger kolonner og FROM velger tabellen. WHERE filtrerer rader, og ORDER BY sorterer resultatet.",
        "SELECT Name FROM Players\nWHERE Points > 100\nORDER BY Points DESC;",
        [
            new("fill", "Fyll inn ordet som velger tabellen.", "SELECT Name ____ Players;", ["from"], null, 0, false, "FROM forteller hvilken tabell radene hentes fra."),
            new("output", "Players: Ada 300, Bo 80, Cy 150. Hva returneres?", "SELECT Name FROM Players\nWHERE Points > 100;", null, ["Ada", "Ada, Cy", "Bo", "Ada, Bo, Cy"], 1, false, "Bare Ada (300) og Cy (150) har over 100."),
            new("fill", "Fyll inn det som mangler for å sortere.", "SELECT * FROM Players\nORDER ____ Points DESC;", ["by"], null, 0, false, "Det heter ORDER BY."),
            new("tf", "WHERE filtrerer rader før de returneres.", null, null, null, 0, true, "WHERE fjerner rader som ikke oppfyller betingelsen."),
            new("tf", "DESC sorterer fra lavest til høyest.", null, null, null, 0, false, "DESC er synkende. ASC er stigende."),
        ]);
}
