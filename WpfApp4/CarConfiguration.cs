using System;

namespace WpfApp4
{
    // выбор юзера и счет цены
    public class CarConfiguration
    {
        // модель, двигатель и цвет
        public int ModelIndex = 0;
        public int EngineIndex = 0;
        public int ColorIndex = 0;

        public bool Option1 = false;
        public bool Option2 = false;
        public bool Option3 = false;
        public bool Option4 = false;
        public bool Option5 = false;

        // кредит
        public int DownPaymentPercent = 20;
        public int Months = 36;

        public string Name = "";
        public string Phone = "";
        public string Email = "";


        public int GetModelPrice()
        {
            return CarData.ModelPrices[ModelIndex];
        }

        public int GetEnginePrice()
        {
            return CarData.EnginePrices[EngineIndex];
        }

        public int GetColorPrice()
        {
            return CarData.ColorPrices[ColorIndex];
        }

        public int GetOptionsPrice()
        {
            int sum = 0;

            if (Option1 == true) { sum = sum + CarData.OptionPrices[0]; }
            if (Option2 == true) { sum = sum + CarData.OptionPrices[1]; }
            if (Option3 == true) { sum = sum + CarData.OptionPrices[2]; }
            if (Option4 == true) { sum = sum + CarData.OptionPrices[3]; }
            if (Option5 == true) { sum = sum + CarData.OptionPrices[4]; }

            return sum;
        }

        public int GetTotalPrice()
        {
            return GetModelPrice() + GetEnginePrice() + GetColorPrice() + GetOptionsPrice();
        }

        public int GetDownPayment()
        {
            return GetTotalPrice() * DownPaymentPercent / 100;
        }

        public int GetLoanAmount()
        {
            return GetTotalPrice() - GetDownPayment();
        }
        public double GetMonthlyPayment()
        {
            return (double)GetLoanAmount() / Months;
        }

        public string GetCarSummary()
        {
            string text = "";

            text = text + "Модель: " + CarData.ModelNames[ModelIndex] + " - " + GetModelPrice() + " руб.\n";
            text = text + "Двигатель: " + CarData.EngineNames[EngineIndex] + " - " + GetEnginePrice() + " руб.\n";
            text = text + "Цвет: " + CarData.ColorNames[ColorIndex] + " - " + GetColorPrice() + " руб.\n";
            text = text + "Опции - " + GetOptionsPrice() + " руб.:\n";

            if (Option1 == true) { text = text + "    " + CarData.OptionNames[0] + "\n"; }
            if (Option2 == true) { text = text + "    " + CarData.OptionNames[1] + "\n"; }
            if (Option3 == true) { text = text + "    " + CarData.OptionNames[2] + "\n"; }
            if (Option4 == true) { text = text + "    " + CarData.OptionNames[3] + "\n"; }
            if (Option5 == true) { text = text + "    " + CarData.OptionNames[4] + "\n"; }

            return text;
        }

        public string GetCreditSummary()
        {
            string text = "";

            text = text + "Первоначальный взнос (" + DownPaymentPercent + "%): " + GetDownPayment() + " руб.\n";
            text = text + "Сумма кредита: " + GetLoanAmount() + " руб.\n";
            text = text + "Срок: " + Months + " мес.\n";
            text = text + "Платёж в месяц: " + Math.Round(GetMonthlyPayment()) + " руб.";

            return text;
        }
    }
}
