using System;
using calculatore_for_mathe;
namespace calculatore_for_mathe
{
    public class calculator
    {
        public double add(double numOne, double numTwo)
        {
            double result = 0;
            try
            {
                result = numOne + numTwo;
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return -1;
            }
        }
        public double minus(double numOne, double numTwo)
        {
            double result = 0;
            try
            {
                result = numOne - numTwo;
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return -1;
            }
        }
        public double division(double numOne, double numTwo)
        {
            double result = 0;
            try
            {
                result = numOne / numTwo;
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return -1;
            }
        }
        public int multiply(int a, int b)
    {
        return a * b;
    }
    public float multiply(float c, float d)
    {
        return c * d;
    }
    public int multiply(int k, int h, int p, int l)
    {
        return k * h * p * l;
    }
    public float multiply(float e, float g, float r, float t)
    {
        return (e * g * r * t);
    }
}
}
