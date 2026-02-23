namespace MealsOnWheels.Business.IBusinessServices
{
    public interface IDataProtection
    {
        string Encrypt(string data);
        string? Decrypt(string data);
    }
}
