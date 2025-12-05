namespace KpayMini.Domain.Features.WalletUser.GetWallet
{
    public class GetWalletService
    {
        private readonly AppDbContext _db;

        public GetWalletService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Result<GetWalletResponseModel>> GetWalletAsync(GetWalletRequestModel requestModel)
        {
            Result<GetWalletResponseModel> model;

            try
            {
                var user = await _db.TblWalletUsers.FirstOrDefaultAsync(u => u.UserId == requestModel.id);
                if (user is null)
                {
                    return Result<GetWalletResponseModel>.NotFound("User is not existed");
                }

                TblWalletUser result = new TblWalletUser()
                {
                    Balance = user.Balance
                };

                model = Result<GetWalletResponseModel>.Sucess("User Retreived Successfully");

            } catch (Exception e)
            {
                return model = Result<GetWalletResponseModel>.Error($"System Error  + {e.Message}");
            }
            return model;
        }
    }
}
