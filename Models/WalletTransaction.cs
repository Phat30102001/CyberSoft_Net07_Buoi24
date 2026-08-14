using System.ComponentModel.DataAnnotations;
namespace buoi18.Models;
public class WalletTransaction
{
    public TransactionMode Type { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Please enter a positive number greater than zero.")]
    public int MoneyCurrency { get; set; }
    public string TransactionTime { get; set; }

        public WalletTransaction(TransactionMode type, int currency, string time)
    {
        Type=type;
        MoneyCurrency=currency;
        TransactionTime=time;
    }
}
public enum TransactionMode
{
    DEPOSIT, WITHDRAW
}