using System;

namespace _08var.Models
{
    public static class PaybackCalculator
    {
        public const double MonthsInYear = 12.0;
        public const string ErrorCost = "Стоимость > 0";
        public const string ErrorSave = "Экономия > 0";

        public static double CalculateMonths(decimal cost, decimal save)
        {
            if (cost <= 0) throw new ArgumentException(ErrorCost);
            if (save <= 0) throw new ArgumentException(ErrorSave);

            return Math.Ceiling((double)(cost / save));
        }
    }
}