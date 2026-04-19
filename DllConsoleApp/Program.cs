using DLLModulesLibrary;

namespace DllConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            InfoModule.GetInfo();
            NumberOperationsModule.IsOddOrEven(12);
            NumberOperationsModule.IsPrime(15);
            NumberOperationsModule.GetFactorial(3);
            Fraction fraction = new Fraction(10, 12);
            Fraction fraction1 = new Fraction(5, 7);
            Console.WriteLine(fraction + fraction1);
            Console.WriteLine(fraction - fraction1);
            Console.WriteLine(fraction / fraction1);
            Console.WriteLine(fraction * fraction1);
            Console.WriteLine(fraction == fraction1);
            Console.WriteLine(fraction.Equals(fraction1));
            Console.WriteLine(fraction.GetHashCode());
            Console.WriteLine(fraction1.GetHashCode());
            Console.WriteLine(fraction.ToString());
            Console.WriteLine(fraction1.ToString());
        }
    }
}
