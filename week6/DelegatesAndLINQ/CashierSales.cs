namespace DelegatesAndLINQ
{
    public class CashierSales
    {
        public string CashierName { get; set; } = "";
        public double SalesAmount { get; set; }

        public CashierSales(string cashierName, double salesAmount)
        {
            CashierName = cashierName;
            SalesAmount = salesAmount;
        }
    }
}
