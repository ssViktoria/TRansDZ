using System.Text.RegularExpressions;

public class TransactionService
{
    private static readonly Regex AddressRegex = new Regex("^0x[a-zA-Z0-9]{40}$");

    public bool Validate(Transaction tx)
    {
        if (tx == null)
        {
            return false;
        }

        if (string.IsNullOrEmpty(tx.From) || string.IsNullOrEmpty(tx.To))
        {
            return false;
        }

        if (tx.From.Length != 42 || tx.To.Length != 42)
        {
            return false;
        }

        return AddressRegex.IsMatch(tx.From) && AddressRegex.IsMatch(tx.To);
    }
}