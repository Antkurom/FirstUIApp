using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace FirstUIApp
{
    // Dispatcher acts as a simple service locator for handler instances and
    // exposes methods the UI code calls to trigger actions (e.g. UpdateCurrencyRates,
    // ConvertCurrency, UpdateInterestCalculateView). It keeps the form thin and
    // avoids tight coupling between UI code and handlers.
    internal class Dispatcher
    {
        private static Dispatcher _dispatcher = null!;
        public static Dispatcher Instance
        {
            get
            {
                if (_dispatcher == null)
                {
                    _dispatcher = new Dispatcher();
                }

                return _dispatcher;
            }
        }

        private CurrencyTransferEventHandler CurrencyManager;
        private LoadEventHandler loadEventHandler;
        private InterestCalculateHandler _interestCalculateHandler;

        // Register event handler overloads are called from `Program.Main` to
        // register concrete handlers that operate on the same MainForm instance.
        public void RegisterEventHandler(CurrencyTransferEventHandler handler)
        {
            CurrencyManager = handler;
        }

        public void RegisterEventHandler(LoadEventHandler _loadEventHandler) {
            loadEventHandler = _loadEventHandler;
        }

        public void RegisterEventHandler(InterestCalculateHandler interestCalculateHandler)
        {
            _interestCalculateHandler = interestCalculateHandler;
        }

        public void LoadAllCurrencies()
        {
            loadEventHandler?.Handle();
        }

        public Task UpdateCurrencyRates()
        {
            // Return the Task from the handler if available, otherwise a completed task
            return CurrencyManager?.CurrencyRatesUpdate() ?? Task.CompletedTask;
        }

        public void ConvertCurrency()
        {
            CurrencyManager?.CurrencyTransfer();
        }

        public void UpdateInterestCalculateView()
        {
            _interestCalculateHandler?.UpdateInterestCalculateView();
        }
    }
}
