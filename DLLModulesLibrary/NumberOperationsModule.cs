namespace DLLModulesLibrary
{
    public class NumberOperationsModule
    {
        public static void IsOddOrEven(int num)
        {
            Console.WriteLine($"The number is ", num % 2 == 0 ? "Even" : "Odd");
        }

        public static bool IsPrime(int num)
        {
            if (num <= 1) return false;

            for (int i = 2; i * i <= num; i++)
            {
                if (num % i == 0)
                    return false;
            }

            return true;
        }

        public static int GetFactorial(int num)
        {
            int result = 1;

            for (int i = 1; i <= num; i++)
            {
                result *= i;
            }

            return result;
        }
    }
}
