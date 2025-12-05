namespace KpayMini.Domain.Features.WalletUser.CreateWalletUser
{
    public class UserRequestModel
    {
        public int id { get; set; }
        public string userName { get; set; }
        public string phoneNo { get; set; }
        public string pinCode { get; set; }

        public decimal ?balance { get; set; }

        public bool ?status { get; set; }
    }
}
