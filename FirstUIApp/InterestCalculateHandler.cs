using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Text;

namespace FirstUIApp
{
    // This handler encapsulates the logic for calculating interest over time and
    // preparing data to be displayed in the interest results grid on `MainForm`.
    // Responsibilities:
    // - Read inputs from the `MainForm` (initial amount, interest rate, years,
    //   monthly contributions, and interest type).
    // - Compute a per-year snapshot (current amount, total interest, etc.) for
    //   either simple or compound interest models.
    // - Update `MainForm` labels for total invested, total interest and final value
    //   and provide a `List<InterestCalculateItem>` which is bound to the
    //   `InterestCalculateView` DataGridView.
    // Notes / assumptions:
    // - The UI presents the interest rate as a percentage (e.g. 5 => 5%).
    // - `InterestType` must be either "Simple" or "Compound" (case-sensitive
    //   to match the ComboBox items configured in the form designer).
    // - Monthly additions are read from the numeric control and converted to
    //   yearly totals by multiplying by 12.
    internal class InterestCalculateHandler
    {
        private readonly MainForm _mainForm;
        public InterestCalculateHandler(MainForm mainForm)
        {
            _mainForm = mainForm;
        }
        // Called by the UI Dispatcher when the user presses the Calculate button.
        // It computes the results and assigns them to the form property which in
        // turn sets the DataGridView DataSource.
        public void UpdateInterestCalculateView()
        {
            _mainForm.InterestCalculateViewGridView = CalculateInterest();
        }
        public List<InterestCalculateItem> CalculateInterest()
        {
            List<InterestCalculateItem> result = new List<InterestCalculateItem>();
            decimal initialAmount = _mainForm.InitialAmount;
            decimal currentAmount = initialAmount;
            string interestType = _mainForm.InterestType;
            // Interpret the interest rate as a percentage in the UI (e.g. 5 for 5%)
            decimal rateDecimal = _mainForm.InterestRate / 100m;
            decimal compoundFactor = 1 + rateDecimal;
            decimal totalInterest = 0;
            decimal moneyAddedPerYear = _mainForm.MoneyAddedPerMonth*12;
            switch (interestType)
            {
                case "Compound":
                    for (int year = 1; year <= _mainForm.InvestmentPeriodYears; year++)
                    {
                        // Add yearly contributions at the beginning of the year,
                        // then apply the interest factor for the year.
                        currentAmount += moneyAddedPerYear;
                        currentAmount *= compoundFactor;
                        // total interest is current amount minus principal + contributions
                        totalInterest = currentAmount - (initialAmount + (moneyAddedPerYear * year));

                        result.Add(new InterestCalculateItem
                        {
                            CurrentAmount = Math.Round(currentAmount, 2, MidpointRounding.AwayFromZero),
                            TotalInterest = Math.Round(totalInterest, 2, MidpointRounding.AwayFromZero),
                            TimePastYears = year,
                            MoneyAddedPerYear = moneyAddedPerYear
                        });
                    }
                    _mainForm.TotalInvested = initialAmount + (moneyAddedPerYear * _mainForm.InvestmentPeriodYears);
                    _mainForm.TotalInterest = Math.Round(totalInterest, 2, MidpointRounding.AwayFromZero);
                    _mainForm.FinalAmount = Math.Round(currentAmount, 2, MidpointRounding.AwayFromZero);
                    return result;
                case "Simple":
                    // For simple interest we calculate interest on the initial principal
                    // and add it to the current amount each year along with yearly contributions.
                    decimal interest = initialAmount * rateDecimal;
                    for (int year = 1; year <= _mainForm.InvestmentPeriodYears; year++)
                    {
                        currentAmount += interest + moneyAddedPerYear;
                        result.Add(new InterestCalculateItem
                        {
                            CurrentAmount = Math.Round(currentAmount, 2, MidpointRounding.AwayFromZero),
                            TotalInterest = Math.Round(interest*year, 2, MidpointRounding.AwayFromZero),
                            TimePastYears = year,
                            MoneyAddedPerYear = moneyAddedPerYear
                        });
                    }
                    _mainForm.TotalInvested = initialAmount + (moneyAddedPerYear * _mainForm.InvestmentPeriodYears);
                    _mainForm.TotalInterest = Math.Round(interest * _mainForm.InvestmentPeriodYears, 2, MidpointRounding.AwayFromZero);
                    _mainForm.FinalAmount = Math.Round(currentAmount, 2, MidpointRounding.AwayFromZero);
                    return result;
                default:
                    // If interest type is unknown, clear totals and return empty list.
                    _mainForm.TotalInvested = 0;
                    _mainForm.TotalInterest = 0;
                    _mainForm.FinalAmount = 0;
                    return result;

            }
        }
    }
    // Represents a single row displayed in the interest results grid view.
    // Each item contains the snapshot after a given year.
    public class InterestCalculateItem
    {
        public decimal CurrentAmount { get; set; }
        public decimal TotalInterest { get; set; }
        public int TimePastYears { get; set; }
        public decimal MoneyAddedPerYear { get; set; }
    }
}
