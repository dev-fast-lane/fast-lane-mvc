using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FastLane.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveQuestionSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Career", "CodeSnippet", "CorrectIndex", "Explanation", "Options", "Rank", "Text" },
                values: new object[,]
                {
                    { 1, 0, null, 2, "<h1> er hovedoverskriften. <head> inneholder metadata, og <header> er en del av siden.", "[\"\\u003Ch6\\u003E\",\"\\u003Chead\\u003E\",\"\\u003Ch1\\u003E\",\"\\u003Cheader\\u003E\"]", 0, "Hvilket HTML-element brukes for den største overskriften?" },
                    { 2, 1, "int Sum(int n)\n{\n    int total = 0;\n    for (int i = 1; i <= n; i++) total += i;\n    return total;\n}", 2, "Løkken legger sammen 1 + 2 + 3, som blir 6.", "[\"3\",\"5\",\"6\",\"0\"]", 0, "Hva returnerer metoden for Sum(3)?" },
                    { 3, 2, null, 1, "SELECT henter rader, for eksempel SELECT * FROM Players.", "[\"GET\",\"SELECT\",\"READ\",\"FETCH\"]", 0, "Hvilket SQL-nøkkelord brukes for å hente data fra en tabell?" }
                });
        }
    }
}
