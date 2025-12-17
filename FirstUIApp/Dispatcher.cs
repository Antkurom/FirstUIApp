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
        private Aplication LoadBeforeStart;

        public void RegisterEventHandler(Aplication appHandle, CurrencyTransferEventHandler handler)
        {
            LoadBeforeStart = appHandle;
            CurrencyManager = handler;
        }

        public void LoadAllCurrencies()
        {
            LoadBeforeStart?.setAllCurrencies();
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
