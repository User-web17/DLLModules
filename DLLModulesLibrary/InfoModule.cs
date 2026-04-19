namespace DLLModulesLibrary
{
    public class InfoModule
    {
        public static string[] lines =
            {
                "No man is an island,",
                "Entire of itself,",
                "Every man is a piece of the continent,",
                "A part of the main.",
                "If a clod be washed away by the sea,",
                "Europe is the less.",
                "As well as if a promontory were.",
                "As well as if a manor of thy friend’s",
                "Or of thine own were:",
                "Any man’s death diminishes me,",
                "Because I am involved in mankind,",
                "And therefore never send to know for whom the bell tolls;",
                "It tolls for thee."
            };

        public static ConsoleColor[] colors =
        {
            ConsoleColor.Red,
            ConsoleColor.Green,
            ConsoleColor.Yellow,
            ConsoleColor.Blue,
            ConsoleColor.Cyan,
            ConsoleColor.Magenta,
            ConsoleColor.White
        };

        public static Random rnd = new Random();
        public static void GetInfo()
        {
            foreach (var line in lines)
            {
                Console.ForegroundColor = colors[rnd.Next(colors.Length)];
                Console.WriteLine(line);
            }

            Console.ResetColor();
        }
    }
}
