using System;

namespace Bank
{
    public class TaskVariant
    {
        public static bool CheckFourDigitNumber(int number)
        {
            int d1 = number / 1000;
            int d2 = (number / 100) % 10;
            int d3 = (number / 10) % 10;
            int d4 = number % 10;
            return (d1 + d2) == (d3 + d4);
        }
    }
}
