using System;
using System.Windows; 
using _08var.Commands;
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

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => !string.IsNullOrEmpty(MonthsResult));

        }

        public string CostText
        {
            get => _costText;
            set => SetProperty(ref _costText, value);
        }

        public string SaveText
        {
            get => _saveText;
            set => SetProperty(ref _saveText, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }

        public string MonthsResult
        {
            get => _monthsResult;
            private set
            {
                SetProperty(ref _monthsResult, value);
                CopyCommand?.RaiseCanExecuteChanged();
            }
        }

        public string YearsResult
        {
            get => _yearsResult;
            private set => SetProperty(ref _yearsResult, value);
        }

        private void Calculate()
        {
            ErrorMessage = string.Empty;
            MonthsResult = "";
            YearsResult = "";

            if (!decimal.TryParse(CostText, out var cost) || cost <= 0)
            {
                ErrorMessage = "Стоимость > 0";
                return;
            }

            if (!decimal.TryParse(SaveText, out var save) || save <= 0)
            {
                ErrorMessage = "Экономия > 0";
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
            }
        }

        private void Reset()
        {
            CostText = "60000";
            SaveText = "2500";
            ErrorMessage = string.Empty;
            MonthsResult = string.Empty;
            YearsResult = string.Empty;
        }

        private void Copy()
        {
            if (!string.IsNullOrEmpty(MonthsResult))
            {
                Clipboard.SetText(MonthsResult);
            }
        }
    }
}