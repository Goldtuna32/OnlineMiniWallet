namespace KpayMini.Domain.Features.WalletUser.ChangePinCode
{
    public class ChangePinService
    {
        private readonly AppDbContext _db;

        public ChangePinService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Result<ChangePinResponseModel>> ChangePinAsync(ChangePinRequestModel requestModel)
        {
            Result<ChangePinResponseModel> result;

            try
            {
                var user = await _db.TblWalletUsers.FirstOrDefaultAsync(x => x.UserId == requestModel.id);
                if (user is null)
                    return Result<ChangePinResponseModel>.NotFound("User not found.");

                

                    user.PinCode = requestModel.newPin;
                await _db.SaveChangesAsync();

                result = Result<ChangePinResponseModel>.Sucess("Pin Code changed successfully.");

            }
            catch (Exception ex)
            {
                result = Result<ChangePinResponseModel>.ValidationError($"An error occurred while changing the PIN: {ex.Message}");
            }
            return result;
        }


    }
}
