namespace KpayMini.Domain.Models.WalletUser
{
    public class UserRequestModel
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string MobileNumber { get; set; } = null!;
        public string PinCode { get; set; } = null!;
    }
}
