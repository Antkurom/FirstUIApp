using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace FirstUIApp
{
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
        private InterestCalculateHandler _interestCalcasdas;

        public void RegisterEventHandler(CurrencyTransferEventHandler handler)
        {
            CurrencyManager = handler;
        }

        public void RegisterEventHandler(LoadEventHandler _loadEventHandler) {
            loadEventHandler = _loadEventHandler;
        }

        public void RegisterEventHandler(InterestCalculateHandler _handler) {
            _interestCalcasdas = _loadEventHandler;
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
    }
}
