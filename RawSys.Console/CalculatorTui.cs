namespace RawSys.Console
{
  using System;
  using System.Globalization;
  using RawSys.Library;
  using Spectre.Console;

  public sealed class CalculatorTui
  {
    private readonly ScientificCalculator calculator = new();
    private AngleUnit angleUnit = AngleUnit.Radians;

    public void Run()
    {
      AnsiConsole.Clear();
      PrintHeader();

      while (true)
      {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<Operation>()
                .Title($"[green]Select operation[/] (angle unit: [yellow]{angleUnit}[/])")
                .PageSize(12)
                .UseConverter(ConvertOperation)
                .AddChoices(Operation.Add, Operation.Subtract, Operation.Multiply, Operation.Divide,
                    Operation.Power, Operation.SquareRoot, Operation.Logarithm,
                    Operation.Sine, Operation.Cosine, Operation.Tangent,
                    Operation.ToggleAngleUnit, Operation.Exit));

        if (choice == Operation.Exit)
        {
          AnsiConsole.MarkupLine("[grey]Goodbye.[/]");
          break;
        }

        if (choice == Operation.ToggleAngleUnit)
        {
          ToggleAngleUnit();
          continue;
        }

        HandleOperation(choice);
      }
    }

    private void HandleOperation(Operation operation)
    {
      try
      {
        switch (operation)
        {
          case Operation.Add:
            ShowResult(calculator.Add(AskDouble("Enter first addend:"), AskDouble("Enter second addend:")));
            break;
          case Operation.Subtract:
            ShowResult(calculator.Subtract(AskDouble("Enter minuend:"), AskDouble("Enter subtrahend:")));
            break;
          case Operation.Multiply:
            ShowResult(calculator.Multiply(AskDouble("Enter multiplicand:"), AskDouble("Enter multiplier:")));
            break;
          case Operation.Divide:
            ShowResult(calculator.Divide(AskDouble("Enter dividend:"), AskDouble("Enter divisor:")));
            break;
          case Operation.Power:
            ShowResult(calculator.Power(AskDouble("Enter base:"), AskDouble("Enter exponent:")));
            break;
          case Operation.SquareRoot:
            ShowResult(calculator.SquareRoot(AskDouble("Enter value:")));
            break;
          case Operation.Logarithm:
            HandleLogarithm();
            break;
          case Operation.Sine:
            ShowResult(calculator.Sin(AskAngle(), angleUnit));
            break;
          case Operation.Cosine:
            ShowResult(calculator.Cos(AskAngle(), angleUnit));
            break;
          case Operation.Tangent:
            ShowResult(calculator.Tan(AskAngle(), angleUnit));
            break;
          default:
            throw new InvalidOperationException("Unsupported calculator operation.");
        }
      }
      catch (Exception ex) when (ex is ArgumentOutOfRangeException or DivideByZeroException or FormatException)
      {
        ShowError(ex.Message);
      }
    }

    private void HandleLogarithm()
    {
      var value = AskDouble("Enter value:");
      var useCustomBase = AnsiConsole.Confirm("Specify a custom base?", false);
      var baseValue = useCustomBase ? AskDouble("Enter base:") : Math.E;
      ShowResult(calculator.Log(value, baseValue));
    }

    private double AskAngle()
    {
      return AskDouble($"Enter angle in {angleUnit}:");
    }

    private double AskDouble(string prompt)
    {
      return AnsiConsole.Prompt(
          new TextPrompt<double>(prompt)
              .Culture(CultureInfo.InvariantCulture)
              .ValidationErrorMessage("[red]Please enter a valid number.[/]"));
    }

    private void ToggleAngleUnit()
    {
      angleUnit = angleUnit == AngleUnit.Radians ? AngleUnit.Degrees : AngleUnit.Radians;
      AnsiConsole.MarkupLine($"[blue]Angle unit set to {angleUnit}.[/]");
    }

    private void ShowResult(double value)
    {
      var table = new Table().Border(TableBorder.Rounded);
      table.AddColumn("Result");
      table.AddRow($"[yellow]{value.ToString("G15", CultureInfo.InvariantCulture)}[/]");
      AnsiConsole.Write(table);
    }

    private void ShowError(string message)
    {
      AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
    }

    private void PrintHeader()
    {
      var panel = new Panel("Scientific Calculator")
      {
        Border = BoxBorder.Rounded,
        Header = new PanelHeader("RawSys"),
      };

      AnsiConsole.Write(panel);
    }

    private string ConvertOperation(Operation operation)
    {
      return operation switch
      {
        Operation.Add => "Add (a + b)",
        Operation.Subtract => "Subtract (a - b)",
        Operation.Multiply => "Multiply (a × b)",
        Operation.Divide => "Divide (a ÷ b)",
        Operation.Power => "Power (a ^ b)",
        Operation.SquareRoot => "Square root",
        Operation.Logarithm => "Logarithm",
        Operation.Sine => "Sine",
        Operation.Cosine => "Cosine",
        Operation.Tangent => "Tangent",
        Operation.ToggleAngleUnit => $"Toggle angle unit (current: {angleUnit})",
        Operation.Exit => "Exit",
        _ => operation.ToString(),
      };
    }

    private enum Operation
    {
      Add,
      Subtract,
      Multiply,
      Divide,
      Power,
      SquareRoot,
      Logarithm,
      Sine,
      Cosine,
      Tangent,
      ToggleAngleUnit,
      Exit,
    }
  }
}
