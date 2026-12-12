using System;

namespace HarborLane.Dock
{
    /// <summary>Prints the receiving labels at North Pier's docks for the warehouse system.</summary>
    public class LabelPrinter
    {
        private readonly string _dock;

        public LabelPrinter(string dock)
        {
            _dock = dock;
        }

        public string PrintPalletLabel(string sku, DateTime received)
        {
            return $"{_dock} | {sku} | pallet | {received:yyyy-MM-dd HH:mm}";
        }

        public string PrintCaseLabel(string sku, DateTime received)
        {
            return $"{_dock} | {sku} | case | {received:yyyy-MM-dd HH:mm}";
        }
    }
}
