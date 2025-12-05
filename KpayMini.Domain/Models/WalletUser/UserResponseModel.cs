namespace KpayMini.Domain.Models.WalletUser
{
    public class UserResponseModel
    {
        public int id { get; set; }

        public string UserName { get; set; } = null!;

        public string MobileNumber { get; set; } = null!;

        public string PinCode { get; set; } = null!;

        public decimal? Balance { get; set; }


    }
}
