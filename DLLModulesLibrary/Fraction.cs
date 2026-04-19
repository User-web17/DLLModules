using System;
using System.Collections.Generic;
using System.Text;

namespace DLLModulesLibrary
{
    public class Fraction
    {
        public int _numerator;
        public int _denominator;

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Denominator cannot be 0");

            _numerator = numerator;
            _denominator = denominator;

            Simplify();
        }

        // Simplification: GCD & Negatives
        private void Simplify()
        {
            int gcd = GCD(Math.Abs(_numerator), Math.Abs(_denominator));
            _numerator /= gcd;
            _denominator /= gcd;

            if (_denominator < 0)
            {
                _numerator *= -1;
                _denominator *= -1;
            }
        }

        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int t = b;
                b = a % b;
                a = t;
            }
            return a;
        }

        public static Fraction operator +(Fraction a, Fraction b)
        {
            return new Fraction(
                a._numerator * b._denominator + b._numerator * a._denominator,
                a._denominator * b._denominator
            );
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            return new Fraction(
                a._numerator * b._denominator - b._numerator * a._denominator,
                a._denominator * b._denominator
            );
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(
                a._numerator * b._numerator,
                a._denominator * b._denominator
            );
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b._numerator == 0)
                throw new DivideByZeroException();

            return new Fraction(
                a._numerator * b._denominator,
                a._denominator * b._numerator
            );
        }

        public static bool operator ==(Fraction a, Fraction b)
        {
            return a._numerator == b._numerator &&
                   a._denominator == b._denominator;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Fraction f)
                return this == f;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_numerator, _denominator);
        }

        public override string ToString()
        {
            return $"Fraction: {_numerator}/{_denominator}";
        }
    }
}
