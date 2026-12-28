using Advent2026.Challenges;
using Spectre.Console;

AnsiConsole.Write(new FigletText("Advent of Code")
    .Centered()
    .Color(Color.Green));

AnsiConsole.Write(new FigletText("2026")
    .Centered()
    .Color(Color.Red));

AnsiConsole.WriteLine();

while (true) {
    var day = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Which day?")
            .AddChoices(Day1.Title)
            .AddChoices(Day2.Title)
            .AddChoices(Day3.Title)
            .AddChoices(Day4.Title)
            .AddChoices(Day5.Title)
            .AddChoices(Day7.Title)
            .AddChoices(Day8.Title)
            .AddChoices(Day9.Title));

    switch (day)
    {
        case Day1.Title:
            Day1.Run();
            break;

        case Day2.Title:
            Day2.Run();
            break;

        case Day3.Title:
            Day3.Run();
            break;

        case Day4.Title:
            Day4.Run();
            break;

        case Day5.Title:
            Day5.Run();
            break;

        case Day7.Title:
            Day7.Run();
            break;

        case Day8.Title:
            Day8.Run();
            break;

        case Day9.Title:
            Day9.Run();
            break;

        default:
            AnsiConsole.MarkupLine("[red]Invalid selection[/]");
            break;
    }
}