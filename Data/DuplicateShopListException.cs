namespace Serbanat_Andreea_Lab7.Data;

public class DuplicateShopListException : Exception
{
    public DuplicateShopListException(string message)
        : base(message)
    {
    }
}
