namespace RawSys.Console
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var app = new CalculatorTui();
            app.Run();
        }
    }
}