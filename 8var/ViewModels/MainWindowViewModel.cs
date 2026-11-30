using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using _08var.Models;

namespace _08var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _costText = "60000";
        private string _saveText = "2500";
        private string _errorMessage = string.Empty;
        private string _monthsResult = string.Empty;
        private string _yearsResult = string.Empty;

        public MainWindowViewModel()
        {
            Calculate(); 
        }

        public string CostText
        {
            get => _costText;
            set
            {
                if (SetProperty(ref _costText, value))
                    Calculate();
            }
        }

        public string SaveText
        {
            get => _saveText;
            set
            {
                if (SetProperty(ref _saveText, value))
                    Calculate();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }

        public string MonthsResult
        {
            get => _monthsResult;
            private set => SetProperty(ref _monthsResult, value);
        }

        public string YearsResult
        {
            get => _yearsResult;
            private set => SetProperty(ref _yearsResult, value);
        }

        private void Calculate()
        {
            ErrorMessage = string.Empty;

            if (!decimal.TryParse(CostText, out var cost) || cost <= 0)
            {
                ErrorMessage = "Стоимость > 0";
                MonthsResult = "";
                YearsResult = "";
                return;
            }

            if (!decimal.TryParse(SaveText, out var save) || save <= 0)
            {
                ErrorMessage = "Экономия > 0";
                MonthsResult = "";
                YearsResult = "";
                return;
            }
            try
            {
                double months = PaybackCalculator.CalculateMonths(cost, save);

                MonthsResult = $"Окупится за: {months:N0} мес.";
                YearsResult = $"Это ≈ {months / PaybackCalculator.MonthsInYear:N1} лет"; 
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                MonthsResult = "";
                YearsResult = "";
            }
        }
    }
}